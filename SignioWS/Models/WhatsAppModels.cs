using System.Collections.Generic;

namespace SignioWS.Models
{
    /// <summary>
    /// Cuerpo de POST api/v1/whatsapp/send/template del API de Signio
    /// (GupshupTemplateRequest). El API toma ApiKey, numero origen y App de la
    /// configuracion de la compania en Seguridad.
    /// </summary>
    public class WhatsAppTemplateRequest
    {
        public string Tenant { get; set; }

        /// <summary>Numero con indicativo del pais, solo digitos.</summary>
        public string Destination { get; set; }

        /// <summary>Name de la plantilla en Data/WhatsappTemplates.json del API.</summary>
        public string TemplateName { get; set; }

        /// <summary>Parametros por nombre; el API los ordena segun ParamNames de la plantilla.</summary>
        public Dictionary<string, string> Values { get; set; }

        public string CallbackData { get; set; }

        /// <summary>
        /// Con Compania y CodigoCliente el API guarda el messageId de Gupshup en
        /// onb_creacion y el webhook actualiza el estado (entregado, leido).
        /// </summary>
        public string Compania { get; set; }

        public string CodigoCliente { get; set; }
    }

    /// <summary>Respuesta del envio (GupshupApiResult del API).</summary>
    public class WhatsAppResultado
    {
        public bool Success { get; set; }
        public int HttpStatusCode { get; set; }
        public string Status { get; set; }
        public string MessageId { get; set; }
        public string ErrorMessage { get; set; }
    }
}
