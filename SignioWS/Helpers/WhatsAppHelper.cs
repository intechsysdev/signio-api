using RestSharp;
using SignioWS.Models;
using System;
using System.Text;
using System.Text.Json;

namespace SignioWS.Helpers
{
    /// <summary>
    /// Envio de la invitacion por WhatsApp a traves del API de Signio
    /// (api/v1/whatsapp/send/template), con las mismas credenciales que IbesHelper.
    /// </summary>
    public static class WhatsAppHelper
    {
        public static string baseUrl = Properties.Settings.Default.BaseUrlSync;
        public static string userName = Properties.Settings.Default.UserName;
        public static string password = Properties.Settings.Default.Password;

        private static readonly JsonSerializerOptions _opciones = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Nunca lanza: cualquier fallo vuelve como Success = false con el detalle,
        /// para que el servicio decida si envia por SMS.
        /// </summary>
        public static WhatsAppResultado SendTemplate(WhatsAppTemplateRequest solicitud)
        {
            try
            {
                string token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{userName}:{password}"));

                var client = new RestClient($"{baseUrl}api/v1/whatsapp/send/template");
                client.Timeout = 60000;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Authorization", $"Basic {token}");
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AddParameter("application/json", JsonSerializer.Serialize(solicitud), ParameterType.RequestBody);

                IRestResponse response = client.Execute(request);

                if (string.IsNullOrWhiteSpace(response.Content) || !response.Content.TrimStart().StartsWith("{"))
                {
                    return new WhatsAppResultado
                    {
                        Success = false,
                        HttpStatusCode = (int)response.StatusCode,
                        ErrorMessage = $"Respuesta inesperada del API ({(int)response.StatusCode}): {response.ErrorMessage ?? response.Content}"
                    };
                }

                // El API responde 200 si Gupshup acepto el mensaje y 400 con el motivo si no.
                var resultado = JsonSerializer.Deserialize<WhatsAppResultado>(response.Content, _opciones);
                resultado.HttpStatusCode = (int)response.StatusCode;
                return resultado;
            }
            catch (Exception ex)
            {
                return new WhatsAppResultado { Success = false, ErrorMessage = ex.Message };
            }
        }
    }
}
