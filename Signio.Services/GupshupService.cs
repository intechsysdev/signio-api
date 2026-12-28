using Microsoft.Extensions.Options;
using Signio.Models.Gupshup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Signio.Services
{
    public interface IGupshupService
    {
        Task<GupshupApiResult> SendTemplateAsync(GupshupTemplateRequest request);
        Task<GupshupApiResult> SendTextAsync(GupshupTextRequest request);
        Task<GupshupApiResult> OptInAsync(GupshupOptInRequest request);
        Task<GupshupApiResult> GetRemoteTemplatesAsync(string tenant);
        GupshupWebhookResult ProcessWebhook(GupshupWebhookEvent webhookEvent, string tenant = null);
        bool IsValidWebhookToken(string token);
        Task<GupshupAppSettings> GetAppSettingsAsync(string tenant);
    }

    /// <summary>
    /// Cliente del API de WhatsApp de Gupshup. La ApiKey, el numero origen, el App Id
    /// y el interruptor ENVIARWHASTAPP salen de la configuracion de la compania en
    /// Seguridad.API (ver SeguridadConfigService); la seccion "Gupshup" del appsettings
    /// aporta urls, plantillas, webhook y mapeo de estados, y puede sobrescribir
    /// valores por tenant.
    /// </summary>
    public class GupshupService : IGupshupService
    {
        private const string DefaultBaseUrl = "https://api.gupshup.io/wa/api/v1/";
        private const string DefaultAppUrl = "https://api.gupshup.io/wa/app/";

        // HttpClient se comparte para no agotar los sockets. La ApiKey viaja en cada
        // HttpRequestMessage porque cambia segun el tenant.
        private static readonly HttpClient _httpClient = new HttpClient();

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly IWhatsappTemplateData _templateData;
        private readonly ICreacionData _creacionData;
        private readonly GupshupSettings _settings;
        private readonly ISeguridadConfigService _seguridad;

        public GupshupService(
            IWhatsappTemplateData templateData,
            ICreacionData creacionData,
            IOptions<GupshupSettings> settings,
            ISeguridadConfigService seguridad)
        {
            _templateData = templateData;
            _creacionData = creacionData;
            _settings = settings.Value;
            _seguridad = seguridad;
        }

        public Task<GupshupAppSettings> GetAppSettingsAsync(string tenant)
        {
            return ResolveAppAsync(tenant);
        }

        /// <summary>Configuracion efectiva del tenant: appsettings + variables de la compania en Seguridad.</summary>
        private async Task<GupshupAppSettings> ResolveAppAsync(string tenant)
        {
            var variables = await _seguridad.GetGupshupAsync(_settings.CompaniaSeguridad(tenant));
            return _settings.ResolveApp(tenant, variables);
        }

        /// <summary>
        /// Envia una plantilla aprobada. La plantilla se resuelve por TemplateId o,
        /// en su defecto, por el TemplateName configurado en Signio.
        /// </summary>
        public async Task<GupshupApiResult> SendTemplateAsync(GupshupTemplateRequest request)
        {
            if (request == null)
            {
                return GupshupApiResult.Fail("El payload de la solicitud es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(request.Destination))
            {
                return GupshupApiResult.Fail("El campo Destination es obligatorio.");
            }

            var app = await ResolveAppAsync(request.Tenant);
            var validation = Validate(app);
            if (validation != null)
            {
                return validation;
            }

            var template = string.IsNullOrWhiteSpace(request.TemplateName)
                ? null
                : _templateData.Get(request.Tenant, request.TemplateName);

            if (template != null && !template.Enabled)
            {
                return GupshupApiResult.Fail("La plantilla '" + request.TemplateName + "' esta deshabilitada.");
            }

            var templateId = string.IsNullOrWhiteSpace(request.TemplateId) ? template?.TemplateId : request.TemplateId;

            if (string.IsNullOrWhiteSpace(templateId))
            {
                return GupshupApiResult.Fail(string.IsNullOrWhiteSpace(request.TemplateName)
                    ? "Debe indicar TemplateId o TemplateName."
                    : "No existe configuracion para la plantilla '" + request.TemplateName + "' del tenant '" + request.Tenant + "'.");
            }

            var parameters = ResolveParams(request, template);

            var templatePayload = new Dictionary<string, object>
            {
                { "id", templateId },
                { "params", parameters }
            };

            var form = new Dictionary<string, string>
            {
                { "channel", "whatsapp" },
                { "source", FirstNotEmpty(request.Source, app.SourceNumber) },
                { "destination", OnlyDigits(request.Destination) },
                { "template", JsonSerializer.Serialize(templatePayload) }
            };

            var media = ResolveMedia(request, template);
            if (media != null)
            {
                form.Add("message", JsonSerializer.Serialize(media));
            }

            if (request.PostbackTexts != null && request.PostbackTexts.Count > 0)
            {
                var postbacks = request.PostbackTexts
                    .Select((text, index) => new Dictionary<string, object> { { "index", index }, { "text", text } })
                    .ToList();

                form.Add("postbackTexts", JsonSerializer.Serialize(postbacks));
            }

            var result = await PostFormAsync(app, "template/msg", form);
            result.TemplateId = templateId;
            result.Destination = request.Destination;
            result.CallbackData = request.CallbackData;

            RegisterMessageId(request, result);

            return result;
        }

        /// <summary>
        /// Envia un mensaje de texto dentro de la ventana de sesion de 24 horas.
        /// </summary>
        public async Task<GupshupApiResult> SendTextAsync(GupshupTextRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Destination))
            {
                return GupshupApiResult.Fail("El campo Destination es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(request.Text))
            {
                return GupshupApiResult.Fail("El campo Text es obligatorio.");
            }

            var app = await ResolveAppAsync(request.Tenant);
            var validation = Validate(app);
            if (validation != null)
            {
                return validation;
            }

            var message = new Dictionary<string, object>
            {
                { "type", "text" },
                { "text", request.Text },
                { "previewUrl", request.PreviewUrl }
            };

            var form = new Dictionary<string, string>
            {
                { "channel", "whatsapp" },
                { "source", FirstNotEmpty(request.Source, app.SourceNumber) },
                { "destination", OnlyDigits(request.Destination) },
                { "message", JsonSerializer.Serialize(message) }
            };

            var result = await PostFormAsync(app, "msg", form);
            result.Destination = request.Destination;

            return result;
        }

        /// <summary>
        /// Registra el opt-in de un numero en el App de Gupshup.
        /// </summary>
        public async Task<GupshupApiResult> OptInAsync(GupshupOptInRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Phone))
            {
                return GupshupApiResult.Fail("El campo Phone es obligatorio.");
            }

            var app = await ResolveAppAsync(request.Tenant);
            var validation = Validate(app, requireSource: false);
            if (validation != null)
            {
                return validation;
            }

            if (string.IsNullOrWhiteSpace(app.AppId))
            {
                return GupshupApiResult.Fail("No hay App Id de Gupshup (WHASTAPPID) para la compania '" + app.CompaniaSeguridad + "'.");
            }

            var form = new Dictionary<string, string> { { "user", OnlyDigits(request.Phone) } };

            return await PostFormAsync(app, app.AppId + "/opt-in", form, useAppUrl: true);
        }

        /// <summary>
        /// Consulta las plantillas registradas en el App de Gupshup.
        /// </summary>
        public async Task<GupshupApiResult> GetRemoteTemplatesAsync(string tenant)
        {
            var app = await ResolveAppAsync(tenant);
            var validation = Validate(app, requireSource: false);
            if (validation != null)
            {
                return validation;
            }

            if (string.IsNullOrWhiteSpace(app.AppId))
            {
                return GupshupApiResult.Fail("No hay App Id de Gupshup (WHASTAPPID) para la compania '" + app.CompaniaSeguridad + "'.");
            }

            try
            {
                using var request = CreateRequest(HttpMethod.Get, app, app.AppId + "/template", useAppUrl: true);
                using var response = await SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                return BuildResult(response, content);
            }
            catch (Exception ex)
            {
                return GupshupApiResult.Fail("Error consultando las plantillas en Gupshup: " + ex.Message);
            }
        }

        /// <summary>
        /// Procesa un evento del webhook. Para los eventos de estado (message-event)
        /// actualiza onb_creacion con el estado equivalente de Signio.
        /// </summary>
        public GupshupWebhookResult ProcessWebhook(GupshupWebhookEvent webhookEvent, string tenant = null)
        {
            var result = new GupshupWebhookResult
            {
                EventType = webhookEvent?.type,
                Tenant = FirstNotEmpty(tenant, _settings.ResolveTenantByAppName(webhookEvent?.app))
            };

            if (webhookEvent?.payload == null)
            {
                result.Detail = "El evento no contiene payload.";
                return result;
            }

            result.MessageId = webhookEvent.payload.id;

            if (!string.Equals(webhookEvent.type, "message-event", StringComparison.OrdinalIgnoreCase))
            {
                result.Detail = "Evento '" + webhookEvent.type + "' recibido sin procesamiento de estado.";
                return result;
            }

            result.MappedState = _settings.MapState(webhookEvent.payload.type);

            if (string.IsNullOrWhiteSpace(result.MappedState))
            {
                result.Detail = "El evento '" + webhookEvent.payload.type + "' no tiene estado mapeado en la configuracion.";
                return result;
            }

            if (!_settings.UpdateStateOnWebhook)
            {
                result.Detail = "La actualizacion de estado por webhook esta deshabilitada.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(result.Tenant))
            {
                result.Detail = "No fue posible resolver el tenant del evento.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(result.MessageId))
            {
                result.Detail = "El evento no contiene el identificador del mensaje.";
                return result;
            }

            _creacionData.SetTenant(result.Tenant);
            result.UpdatedRows = _creacionData.UpdateStateByMessageId(result.MessageId, result.MappedState);
            result.Handled = true;
            result.Detail = result.UpdatedRows > 0
                ? "Estado actualizado."
                : "No se encontro un registro con el messageId recibido.";

            return result;
        }

        /// <summary>
        /// Valida el token del webhook cuando hay uno configurado.
        /// </summary>
        public bool IsValidWebhookToken(string token)
        {
            if (string.IsNullOrWhiteSpace(_settings.WebhookToken))
            {
                return true;
            }

            return string.Equals(_settings.WebhookToken, token, StringComparison.Ordinal);
        }

        /// <summary>
        /// Guarda el messageId devuelto por Gupshup en onb_creacion para poder
        /// correlacionar los eventos posteriores del webhook.
        /// </summary>
        private void RegisterMessageId(GupshupTemplateRequest request, GupshupApiResult result)
        {
            if (!result.Success
                || string.IsNullOrWhiteSpace(result.MessageId)
                || string.IsNullOrWhiteSpace(request.Tenant)
                || string.IsNullOrWhiteSpace(request.Compania)
                || string.IsNullOrWhiteSpace(request.CodigoCliente))
            {
                return;
            }

            try
            {
                _creacionData.SetTenant(request.Tenant);
                _creacionData.UpdateState(
                    request.Compania,
                    request.CodigoCliente,
                    result.MessageId,
                    FirstNotEmpty(request.Estado, _settings.MapState("submitted"), "P"),
                    request.NumeroOnbase ?? string.Empty);
            }
            catch (Exception ex)
            {
                // El envio ya fue aceptado por Gupshup; el fallo al persistir no debe tumbar la respuesta.
                result.ErrorMessage = "Mensaje enviado pero no se pudo actualizar onb_creacion: " + ex.Message;
            }
        }

        private static List<string> ResolveParams(GupshupTemplateRequest request, WhatsappTemplateE template)
        {
            if (request.Params != null && request.Params.Count > 0)
            {
                return request.Params.Select(x => x ?? string.Empty).ToList();
            }

            if (request.Values == null || request.Values.Count == 0)
            {
                return new List<string>();
            }

            // Sin ParamNames configurados no hay un orden confiable, se respeta el orden de llegada.
            if (template?.ParamNames == null || template.ParamNames.Count == 0)
            {
                return request.Values.Values.Select(x => x ?? string.Empty).ToList();
            }

            return template.ParamNames
                .Select(name =>
                {
                    var item = request.Values.FirstOrDefault(x => string.Equals(x.Key, name, StringComparison.OrdinalIgnoreCase));
                    return item.Value ?? string.Empty;
                })
                .ToList();
        }

        /// <summary>
        /// Arma el objeto "message" con la media de la cabecera segun el formato que
        /// espera Gupshup: image usa originalUrl/previewUrl, y file, video y audio usan url.
        /// </summary>
        private static Dictionary<string, object> ResolveMedia(GupshupTemplateRequest request, WhatsappTemplateE template)
        {
            var type = FirstNotEmpty(request.Media?.Type, template?.HeaderType);
            var url = FirstNotEmpty(request.Media?.Url, template?.HeaderUrl);

            if (string.IsNullOrWhiteSpace(type)
                || string.Equals(type, "none", StringComparison.OrdinalIgnoreCase)
                || string.Equals(type, "text", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            type = type.Trim().ToLowerInvariant();

            // WhatsApp lo llama document, Gupshup lo llama file.
            if (type == "document")
            {
                type = "file";
            }

            var media = new Dictionary<string, object> { { "type", type } };

            if (type == "image")
            {
                media.Add("originalUrl", url);
                media.Add("previewUrl", url);
            }
            else
            {
                media.Add("url", url);
            }

            var filename = FirstNotEmpty(request.Media?.Filename, template?.HeaderFilename);
            if (type == "file" && !string.IsNullOrWhiteSpace(filename))
            {
                media.Add("filename", filename);
            }

            var caption = request.Media?.Caption;
            if (!string.IsNullOrWhiteSpace(caption) && type != "audio")
            {
                media.Add("caption", caption);
            }

            return media;
        }

        private GupshupApiResult Validate(GupshupAppSettings app, bool requireSource = true)
        {
            if (!app.Enabled)
            {
                return GupshupApiResult.Fail(app.DisabledReason
                    ?? "La integracion con Gupshup esta deshabilitada para el tenant '" + app.Tenant + "'.");
            }

            // Sin la configuracion de Seguridad, el mensaje lo dice: el problema no es la variable.
            var origen = app.ConfigSeguridad
                ? " en Seguridad para la compania '" + app.CompaniaSeguridad + "'"
                : " (no se pudo leer la configuracion de '" + app.CompaniaSeguridad + "' en Seguridad.API y el appsettings no la trae)";

            if (string.IsNullOrWhiteSpace(app.ApiKey))
            {
                return GupshupApiResult.Fail("No hay ApiKey de Gupshup (WHASTAPPAPI)" + origen + ".");
            }

            if (requireSource && string.IsNullOrWhiteSpace(app.SourceNumber))
            {
                return GupshupApiResult.Fail("No hay numero origen de WhatsApp (WHASTAPPPHONE)" + origen + ".");
            }

            // src.name ya no se envia: la app EVA manda las plantillas sin el y Gupshup las acepta.
            return null;
        }

        private async Task<GupshupApiResult> PostFormAsync(
            GupshupAppSettings app,
            string path,
            Dictionary<string, string> form,
            bool useAppUrl = false)
        {
            try
            {
                using var request = CreateRequest(HttpMethod.Post, app, path, useAppUrl);
                request.Content = new FormUrlEncodedContent(
                    form.Where(x => !string.IsNullOrWhiteSpace(x.Value)));

                using var response = await SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();

                return BuildResult(response, body);
            }
            catch (Exception ex)
            {
                return GupshupApiResult.Fail("Error invocando el API de Gupshup: " + ex.Message);
            }
        }

        private HttpRequestMessage CreateRequest(HttpMethod method, GupshupAppSettings app, string path, bool useAppUrl = false)
        {
            var baseUrl = useAppUrl
                ? FirstNotEmpty(_settings.AppUrl, DefaultAppUrl)
                : FirstNotEmpty(_settings.BaseUrl, DefaultBaseUrl);

            if (!baseUrl.EndsWith("/"))
            {
                baseUrl += "/";
            }

            var request = new HttpRequestMessage(method, new Uri(new Uri(baseUrl), path));
            request.Headers.Add("apikey", app.ApiKey);
            request.Headers.Add("Accept", "application/json");

            return request;
        }

        /// <summary>
        /// Envia la solicitud aplicando el timeout configurado sin alterar el HttpClient compartido.
        /// </summary>
        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            var seconds = _settings.TimeoutSeconds > 0 ? _settings.TimeoutSeconds : 30;

            using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(seconds));

            return await _httpClient.SendAsync(request, cancellation.Token);
        }

        private static GupshupApiResult BuildResult(HttpResponseMessage response, string body)
        {
            var result = new GupshupApiResult
            {
                Success = response.IsSuccessStatusCode,
                HttpStatusCode = (int)response.StatusCode,
                RawResponse = body
            };

            if (!string.IsNullOrWhiteSpace(body) && body.TrimStart().StartsWith("{"))
            {
                try
                {
                    var parsed = JsonSerializer.Deserialize<GupshupSendResponse>(body, _jsonOptions);
                    result.Status = parsed?.status;
                    result.MessageId = parsed?.messageId;

                    if (!result.Success)
                    {
                        result.ErrorMessage = parsed?.message ?? body;
                    }
                }
                catch (JsonException)
                {
                    result.ErrorMessage = result.Success ? null : body;
                }
            }
            else if (!result.Success)
            {
                result.ErrorMessage = body;
            }

            return result;
        }

        private static string OnlyDigits(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? value
                : new string(value.Where(char.IsDigit).ToArray());
        }

        private static string FirstNotEmpty(params string[] values)
        {
            return values?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        }
    }
}
