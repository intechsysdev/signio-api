using System;
using System.Collections.Generic;

namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Payload genérico para enviar una plantilla (HSM) de WhatsApp a través de Gupshup.
    /// Se puede indicar la plantilla por Id (el uuid que entrega Gupshup) o por Name
    /// (el nombre lógico configurado en el endpoint de plantillas).
    /// </summary>
    public class GupshupTemplateRequest
    {
        /// <summary>Tenant al que pertenece el envío (RE, KR, DD, LA, PR). Resuelve App, ApiKey y origen.</summary>
        public string Tenant { get; set; }

        /// <summary>Número destino en formato internacional sin signos. Ej: 573001234567</summary>
        public string Destination { get; set; }

        /// <summary>Id de la plantilla aprobada en Gupshup. Opcional si se envía TemplateName.</summary>
        public string TemplateId { get; set; }

        /// <summary>Nombre lógico de la plantilla configurada en Signio. Opcional si se envía TemplateId.</summary>
        public string TemplateName { get; set; }

        /// <summary>Parámetros posicionales de la plantilla ({{1}}, {{2}}, ...).</summary>
        public List<string> Params { get; set; }

        /// <summary>
        /// Parámetros por nombre. Se ordenan usando ParamNames de la plantilla configurada.
        /// Se ignora cuando se envía Params.
        /// </summary>
        public Dictionary<string, string> Values { get; set; }

        /// <summary>Archivo opcional para la cabecera de la plantilla (imagen, video o documento).</summary>
        public GupshupMedia Media { get; set; }

        /// <summary>Textos de los botones tipo quick reply con postback.</summary>
        public List<string> PostbackTexts { get; set; }

        /// <summary>Número origen. Si viene vacío se toma el configurado para el tenant.</summary>
        public string Source { get; set; }

        /// <summary>Ya no se usa. Se conserva por compatibilidad.</summary>
        public string SrcName { get; set; }

        /// <summary>Dato libre de correlación que se devuelve en la respuesta del envío.</summary>
        public string CallbackData { get; set; }

        /// <summary>Compañía del cliente, tal como viene en Creacion/GetList. Se usa para guardar el messageId devuelto.</summary>
        public string Compania { get; set; }

        /// <summary>Código del cliente. Se usa para guardar el messageId devuelto.</summary>
        public string CodigoCliente { get; set; }

        /// <summary>Número de la solicitud en OnBase, si ya lo tiene.</summary>
        public string NumeroOnbase { get; set; }

        /// <summary>Estado con el que queda el cliente después del envío. Si se omite, P.</summary>
        public string Estado { get; set; }
    }

    /// <summary>
    /// Payload para enviar un mensaje de sesión (ventana de 24 horas) por WhatsApp.
    /// </summary>
    public class GupshupTextRequest
    {
        public string Tenant { get; set; }
        public string Destination { get; set; }
        public string Text { get; set; }
        public bool PreviewUrl { get; set; }
        public string Source { get; set; }

        /// <summary>Ya no se usa. Se conserva por compatibilidad.</summary>
        public string SrcName { get; set; }
    }

    /// <summary>
    /// Archivo adjunto a la cabecera de una plantilla.
    /// </summary>
    public class GupshupMedia
    {
        /// <summary>Tipo de archivo: image, video, document o text.</summary>
        public string Type { get; set; }

        /// <summary>URL pública del archivo.</summary>
        public string Url { get; set; }

        /// <summary>Nombre del archivo, aplica para documentos.</summary>
        public string Filename { get; set; }

        /// <summary>Texto que acompaña al archivo.</summary>
        public string Caption { get; set; }
    }

    /// <summary>
    /// Solicitud de opt-in de un número en el App de Gupshup.
    /// </summary>
    public class GupshupOptInRequest
    {
        public string Tenant { get; set; }
        public string Phone { get; set; }
    }
}
