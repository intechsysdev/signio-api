using System;
using System.Collections.Generic;

namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Payload generico para enviar una plantilla (HSM) de WhatsApp a traves de Gupshup.
    /// Se puede indicar la plantilla por Id (el uuid que entrega Gupshup) o por Name
    /// (el nombre logico configurado en el endpoint de plantillas).
    /// </summary>
    public class GupshupTemplateRequest
    {
        /// <summary>Tenant al que pertenece el envio (RE, KR, DD, LA, PR). Resuelve App, ApiKey y origen.</summary>
        public string Tenant { get; set; }

        /// <summary>Numero destino en formato internacional sin signos. Ej: 573001234567</summary>
        public string Destination { get; set; }

        /// <summary>Id de la plantilla aprobada en Gupshup. Opcional si se envia TemplateName.</summary>
        public string TemplateId { get; set; }

        /// <summary>Nombre logico de la plantilla configurada en Signio. Opcional si se envia TemplateId.</summary>
        public string TemplateName { get; set; }

        /// <summary>Parametros posicionales de la plantilla ({{1}}, {{2}}, ...).</summary>
        public List<string> Params { get; set; }

        /// <summary>
        /// Parametros por nombre. Se ordenan usando ParamNames de la plantilla configurada.
        /// Se ignora cuando se envia Params.
        /// </summary>
        public Dictionary<string, string> Values { get; set; }

        /// <summary>Media opcional para la cabecera de la plantilla (imagen, video o documento).</summary>
        public GupshupMedia Media { get; set; }

        /// <summary>Textos de los botones tipo quick reply con postback.</summary>
        public List<string> PostbackTexts { get; set; }

        /// <summary>Numero origen. Si viene vacio se toma el configurado para el tenant.</summary>
        public string Source { get; set; }

        /// <summary>Ya no se usa: src.name no se envia a Gupshup. Se conserva para no romper a quien lo mande.</summary>
        public string SrcName { get; set; }

        /// <summary>Dato libre de correlacion que se devuelve en la respuesta del envio.</summary>
        public string CallbackData { get; set; }

        /// <summary>Compania del registro en onb_creacion, usado para guardar el messageId devuelto.</summary>
        public string Compania { get; set; }

        /// <summary>Codigo de cliente en onb_creacion, usado para guardar el messageId devuelto.</summary>
        public string CodigoCliente { get; set; }

        /// <summary>Numero de onbase asociado, usado al actualizar onb_creacion.</summary>
        public string NumeroOnbase { get; set; }

        /// <summary>Estado inicial a registrar en onb_creacion cuando se actualiza el registro.</summary>
        public string Estado { get; set; }
    }

    /// <summary>
    /// Payload para enviar un mensaje de sesion (ventana de 24 horas) por WhatsApp.
    /// </summary>
    public class GupshupTextRequest
    {
        public string Tenant { get; set; }
        public string Destination { get; set; }
        public string Text { get; set; }
        public bool PreviewUrl { get; set; }
        public string Source { get; set; }

        /// <summary>Ya no se usa: src.name no se envia a Gupshup.</summary>
        public string SrcName { get; set; }
    }

    /// <summary>
    /// Media adjunta a la cabecera de una plantilla.
    /// </summary>
    public class GupshupMedia
    {
        /// <summary>Tipo de media: image, video, document o text.</summary>
        public string Type { get; set; }

        /// <summary>Url publica del archivo.</summary>
        public string Url { get; set; }

        /// <summary>Nombre del archivo, aplica para documentos.</summary>
        public string Filename { get; set; }

        /// <summary>Texto que acompana la media.</summary>
        public string Caption { get; set; }
    }

    /// <summary>
    /// Solicitud de opt-in de un numero en el App de Gupshup.
    /// </summary>
    public class GupshupOptInRequest
    {
        public string Tenant { get; set; }
        public string Phone { get; set; }
    }
}
