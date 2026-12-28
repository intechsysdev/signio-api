using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signio.Models.Gupshup;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Signio.Services
{
    public interface ISeguridadConfigService
    {
        /// <summary>
        /// Variables de Gupshup de la compania leidas de Seguridad.API, o null si no
        /// se pudieron leer y no hay una copia anterior.
        /// </summary>
        Task<GupshupVariablesCompania> GetGupshupAsync(string compania, CancellationToken cancellation = default);

        /// <summary>Lee ya las variables de las companias indicadas (arranque del API).</summary>
        Task PrecargarAsync(IEnumerable<string> companias, CancellationToken cancellation = default);
    }

    /// <summary>
    /// Lee la configuracion por compania de Seguridad.API
    /// (GET api/v1/ApplicationConfig/GetSettingsCompany/{cmpy}/isProd/{isProd}) y la
    /// guarda en memoria. Si Seguridad no responde se sigue usando la ultima copia
    /// buena, para que una caida de Seguridad no corte los envios.
    /// </summary>
    public class SeguridadConfigService : ISeguridadConfigService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        // Compartida entre solicitudes: el servicio se registra como singleton.
        private readonly ConcurrentDictionary<string, GupshupVariablesCompania> _cache =
            new ConcurrentDictionary<string, GupshupVariablesCompania>(StringComparer.OrdinalIgnoreCase);

        private readonly SeguridadSettings _settings;
        private readonly ILogger<SeguridadConfigService> _logger;

        public SeguridadConfigService(IOptions<SeguridadSettings> settings, ILogger<SeguridadConfigService> logger)
        {
            _settings = settings.Value ?? new SeguridadSettings();
            _logger = logger;
        }

        public async Task<GupshupVariablesCompania> GetGupshupAsync(string compania, CancellationToken cancellation = default)
        {
            if (!_settings.Habilitado || string.IsNullOrWhiteSpace(compania))
            {
                return null;
            }

            compania = compania.Trim();
            var minutos = _settings.CacheMinutes > 0 ? _settings.CacheMinutes : 10;

            if (_cache.TryGetValue(compania, out var vigente) && vigente.Fecha.AddMinutes(minutos) > DateTime.Now)
            {
                return vigente;
            }

            try
            {
                var leida = await LeerAsync(compania, cancellation);
                _cache[compania] = leida;
                return leida;
            }
            catch (Exception ex)
            {
                if (_cache.TryGetValue(compania, out var anterior))
                {
                    _logger.LogWarning(ex,
                        "No se pudo leer la configuracion de {Compania} en Seguridad.API; se usa la copia del {Fecha}.",
                        compania, anterior.Fecha);
                    return anterior;
                }

                _logger.LogError(ex, "No se pudo leer la configuracion de {Compania} en Seguridad.API y no hay copia anterior.", compania);
                return null;
            }
        }

        public async Task PrecargarAsync(IEnumerable<string> companias, CancellationToken cancellation = default)
        {
            foreach (var compania in companias.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var leida = await GetGupshupAsync(compania, cancellation);
                if (leida != null)
                {
                    _logger.LogInformation(
                        "Configuracion de Gupshup precargada para {Compania}: ApiKey {ApiKey}, numero {Numero}, App {AppId}, ENVIARWHASTAPP {Enviar}.",
                        compania,
                        string.IsNullOrWhiteSpace(leida.ApiKey) ? "sin valor" : "ok",
                        string.IsNullOrWhiteSpace(leida.SourceNumber) ? "sin valor" : "ok",
                        string.IsNullOrWhiteSpace(leida.AppId) ? "sin valor" : "ok",
                        leida.EnviarWhatsApp ? "SI" : "NO");
                }
            }
        }

        private async Task<GupshupVariablesCompania> LeerAsync(string compania, CancellationToken cancellation)
        {
            var url = _settings.Url.TrimEnd('/') + "/api/v1/ApplicationConfig/GetSettingsCompany/"
                + Uri.EscapeDataString(compania) + "/isProd/" + (_settings.IsProd ? "true" : "false");

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            timeout.CancelAfter(TimeSpan.FromSeconds(_settings.TimeoutSeconds > 0 ? _settings.TimeoutSeconds : 15));

            using var respuesta = await _httpClient.GetAsync(url, timeout.Token);
            var contenido = await respuesta.Content.ReadAsStringAsync(timeout.Token);
            if (!respuesta.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    "Seguridad.API respondio " + (int)respuesta.StatusCode + " para " + compania + ": " + Recortar(contenido, 200));
            }

            // El endpoint devuelve un diccionario nombre -> valor de la compania.
            var variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using (var json = JsonDocument.Parse(contenido))
            {
                if (json.RootElement.ValueKind != JsonValueKind.Object)
                {
                    throw new FormatException("Seguridad.API no devolvio un objeto para " + compania + ".");
                }

                foreach (var propiedad in json.RootElement.EnumerateObject())
                {
                    variables[propiedad.Name.Trim()] = propiedad.Value.ValueKind == JsonValueKind.String
                        ? propiedad.Value.GetString()?.Trim()
                        : propiedad.Value.ToString();
                }
            }

            return new GupshupVariablesCompania
            {
                ApiKey = Valor(variables, "WHASTAPPAPI", "WHATSAPPAPI"),
                SourceNumber = Valor(variables, "WHASTAPPPHONE", "WHATSAPPPHONE"),
                AppId = Valor(variables, "WHASTAPPID", "WHATSAPPID"),
                EnviarWhatsApp = string.Equals(Valor(variables, "ENVIARWHASTAPP", "ENVIARWHATSAPP"), "SI", StringComparison.OrdinalIgnoreCase),
                Fecha = DateTime.Now
            };
        }

        private static string Valor(Dictionary<string, string> variables, params string[] nombres)
        {
            foreach (var nombre in nombres)
            {
                if (variables.TryGetValue(nombre, out var valor) && !string.IsNullOrWhiteSpace(valor))
                {
                    return valor.Trim();
                }
            }

            return null;
        }

        private static string Recortar(string texto, int largo)
        {
            return string.IsNullOrEmpty(texto) || texto.Length <= largo ? texto : texto.Substring(0, largo);
        }
    }
}
