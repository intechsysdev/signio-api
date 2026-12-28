using System;
using System.Collections.Generic;
using System.Linq;

namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Configuracion general de la integracion con Gupshup (seccion "Gupshup" del appsettings.json).
    /// Los valores por tenant (Apps) sobrescriben los valores globales cuando vienen informados.
    /// </summary>
    public class GupshupSettings
    {
        /// <summary>Habilita o deshabilita el envio real hacia Gupshup.</summary>
        public bool Enabled { get; set; }

        /// <summary>Url base del API de Gupshup. Ej: https://api.gupshup.io/wa/api/v1/ </summary>
        public string BaseUrl { get; set; }

        /// <summary>Url base del API de partner/app de Gupshup. Ej: https://api.gupshup.io/wa/app/ </summary>
        public string AppUrl { get; set; }

        /// <summary>ApiKey global (header "apikey"). Se puede sobrescribir por tenant.</summary>
        public string ApiKey { get; set; }

        /// <summary>Nombre del App de Gupshup (parametro src.name).</summary>
        public string AppName { get; set; }

        /// <summary>Identificador del App de Gupshup (usado para opt-in y consulta de plantillas).</summary>
        public string AppId { get; set; }

        /// <summary>Numero de WhatsApp origen registrado en Gupshup (parametro source).</summary>
        public string SourceNumber { get; set; }

        /// <summary>Url publica del webhook que se registra en Gupshup (solo informativa/documentacion).</summary>
        public string CallbackUrl { get; set; }

        /// <summary>Token opcional para validar el webhook. Si esta vacio no se valida.</summary>
        public string WebhookToken { get; set; }

        /// <summary>Nombre del header donde se espera el token del webhook.</summary>
        public string WebhookTokenHeader { get; set; }

        /// <summary>Ruta del archivo json con la configuracion de plantillas.</summary>
        public string TemplatesFile { get; set; }

        /// <summary>Timeout en segundos de las llamadas al API.</summary>
        public int TimeoutSeconds { get; set; }

        /// <summary>Tenant usado cuando el webhook no permite resolverlo por el nombre del App.</summary>
        public string DefaultTenant { get; set; }

        /// <summary>Indica si el webhook debe actualizar el estado en onb_creacion.</summary>
        public bool UpdateStateOnWebhook { get; set; }

        /// <summary>Configuracion particular por tenant.</summary>
        public List<GupshupAppSettings> Apps { get; set; }

        /// <summary>
        /// Mapeo entre el tipo de evento de Gupshup (enqueued, sent, delivered, read, failed)
        /// y el estado que maneja Signio en onb_creacion (P, E, O).
        /// </summary>
        public Dictionary<string, string> StateMapping { get; set; }

        /// <summary>
        /// Resuelve la configuracion efectiva de un tenant combinando los valores
        /// particulares del App con los valores globales.
        /// </summary>
        public GupshupAppSettings ResolveApp(string tenant)
        {
            return ResolveApp(tenant, null);
        }

        /// <summary>
        /// Resuelve la configuracion efectiva de un tenant. Prioridad de cada valor:
        /// 1) el App del tenant en este appsettings (si viene informado),
        /// 2) las variables de la compania en Seguridad.API,
        /// 3) los valores globales de este appsettings.
        /// Con variables de Seguridad, ENVIARWHASTAPP debe estar en SI para enviar.
        /// </summary>
        public GupshupAppSettings ResolveApp(string tenant, GupshupVariablesCompania seguridad)
        {
            var app = FindApp(tenant);
            var enabledLocal = app == null ? Enabled : (app.Enabled && Enabled);

            var resultado = new GupshupAppSettings
            {
                Tenant = app?.Tenant ?? tenant,
                CompaniaSeguridad = CompaniaSeguridad(tenant),
                Enabled = enabledLocal,
                ApiKey = Coalesce(app?.ApiKey, seguridad?.ApiKey, ApiKey),
                AppName = Coalesce(app?.AppName, AppName),
                AppId = Coalesce(app?.AppId, seguridad?.AppId, AppId),
                SourceNumber = Coalesce(app?.SourceNumber, seguridad?.SourceNumber, SourceNumber),
                CallbackUrl = Coalesce(app?.CallbackUrl, CallbackUrl),
                ConfigSeguridad = seguridad != null,
                FechaSeguridad = seguridad?.Fecha
            };

            if (!enabledLocal)
            {
                resultado.DisabledReason = "La integracion con Gupshup esta deshabilitada en el appsettings de Signio para el tenant '" + resultado.Tenant + "'.";
            }
            else if (seguridad != null && !seguridad.EnviarWhatsApp)
            {
                resultado.Enabled = false;
                resultado.DisabledReason = "ENVIARWHASTAPP no esta en SI para la compania '" + resultado.CompaniaSeguridad + "' en Seguridad.";
            }

            return resultado;
        }

        /// <summary>Codigo de compania con el que se consulta Seguridad.API para el tenant.</summary>
        public string CompaniaSeguridad(string tenant)
        {
            return Coalesce(FindApp(tenant)?.CompaniaSeguridad, tenant);
        }

        private GupshupAppSettings FindApp(string tenant)
        {
            if (Apps == null || string.IsNullOrWhiteSpace(tenant))
            {
                return null;
            }

            return Apps.FirstOrDefault(x => string.Equals(x.Tenant, tenant, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Resuelve el tenant a partir del nombre del App que envia el webhook.
        /// </summary>
        public string ResolveTenantByAppName(string appName)
        {
            if (Apps != null && !string.IsNullOrWhiteSpace(appName))
            {
                var app = Apps.FirstOrDefault(x => string.Equals(x.AppName, appName, StringComparison.OrdinalIgnoreCase));
                if (app != null)
                {
                    return app.Tenant;
                }
            }

            return DefaultTenant;
        }

        /// <summary>
        /// Traduce el tipo de evento de Gupshup al estado interno de Signio.
        /// Devuelve null cuando el evento no esta mapeado.
        /// </summary>
        public string MapState(string eventType)
        {
            if (StateMapping == null || string.IsNullOrWhiteSpace(eventType))
            {
                return null;
            }

            var item = StateMapping.FirstOrDefault(x => string.Equals(x.Key, eventType, StringComparison.OrdinalIgnoreCase));
            return string.IsNullOrWhiteSpace(item.Value) ? null : item.Value;
        }

        private static string Coalesce(params string[] values)
        {
            return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
        }
    }

    /// <summary>
    /// Configuracion de un App de Gupshup asociado a un tenant.
    /// </summary>
    public class GupshupAppSettings
    {
        public string Tenant { get; set; }

        /// <summary>
        /// Compania con la que se leen las variables en Seguridad.API. Vacio = el
        /// mismo codigo del tenant.
        /// </summary>
        public string CompaniaSeguridad { get; set; }

        public bool Enabled { get; set; } = true;
        public string ApiKey { get; set; }

        /// <summary>
        /// Nombre del App en Gupshup. Ya no se envia como src.name; solo sirve para
        /// resolver el tenant de los eventos del webhook.
        /// </summary>
        public string AppName { get; set; }
        public string AppId { get; set; }
        public string SourceNumber { get; set; }
        public string CallbackUrl { get; set; }

        // ---- Solo en la configuracion resuelta (no se leen del appsettings) ----

        /// <summary>Se pudieron leer las variables de la compania en Seguridad.API.</summary>
        public bool ConfigSeguridad { get; set; }

        /// <summary>Momento en que se leyeron las variables de Seguridad.API.</summary>
        public DateTime? FechaSeguridad { get; set; }

        /// <summary>Por que esta deshabilitado el envio, cuando Enabled es false.</summary>
        public string DisabledReason { get; set; }
    }

    /// <summary>
    /// Variables de Gupshup de una compania, tal como las devuelve Seguridad.API
    /// (GetSettingsCompany). Se aceptan las dos escrituras: WHASTAPP* (la de las
    /// filas reales) y WHATSAPP*.
    /// </summary>
    public class GupshupVariablesCompania
    {
        /// <summary>WHASTAPPAPI: ApiKey del App (header apikey).</summary>
        public string ApiKey { get; set; }

        /// <summary>WHASTAPPPHONE: numero de WhatsApp origen.</summary>
        public string SourceNumber { get; set; }

        /// <summary>WHASTAPPID: identificador del App (opt-in y consulta de plantillas).</summary>
        public string AppId { get; set; }

        /// <summary>ENVIARWHASTAPP = SI: interruptor de WhatsApp de la compania.</summary>
        public bool EnviarWhatsApp { get; set; }

        public DateTime Fecha { get; set; }
    }
}
