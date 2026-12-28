using System;
using System.Collections.Generic;

namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Configuracion local de una plantilla de WhatsApp. Permite invocar las plantillas
    /// por un nombre logico sin tener que conocer el id que asigna Gupshup.
    /// </summary>
    public class WhatsappTemplateE
    {
        /// <summary>Nombre logico con el que Signio invoca la plantilla.</summary>
        public string Name { get; set; }

        /// <summary>Tenant propietario de la plantilla.</summary>
        public string Tenant { get; set; }

        /// <summary>Id (uuid) de la plantilla aprobada en Gupshup.</summary>
        public string TemplateId { get; set; }

        /// <summary>Nombre del elemento tal como quedo registrado en Gupshup.</summary>
        public string ElementName { get; set; }

        /// <summary>Codigo de idioma. Ej: es, es_CO, en_US.</summary>
        public string Language { get; set; }

        /// <summary>Categoria declarada en Gupshup: MARKETING, UTILITY o AUTHENTICATION.</summary>
        public string Category { get; set; }

        /// <summary>Cuerpo de la plantilla con los marcadores {{1}}, {{2}}, ... Sirve de referencia y preview.</summary>
        public string Body { get; set; }

        /// <summary>
        /// Nombres de los parametros en el orden que espera la plantilla.
        /// Permite enviar Values por nombre en lugar de Params por posicion.
        /// </summary>
        public List<string> ParamNames { get; set; }

        /// <summary>Tipo de cabecera: none, text, image, video o document.</summary>
        public string HeaderType { get; set; }

        /// <summary>Url por defecto de la media de cabecera cuando aplica.</summary>
        public string HeaderUrl { get; set; }

        /// <summary>Nombre por defecto del archivo de cabecera cuando la cabecera es un documento.</summary>
        public string HeaderFilename { get; set; }

        /// <summary>Indica si la plantilla esta habilitada para su uso.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Descripcion funcional de la plantilla.</summary>
        public string Description { get; set; }

        /// <summary>Fecha de la ultima actualizacion de la configuracion.</summary>
        public string UpdatedAt { get; set; }
    }
}
