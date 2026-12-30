using System;
using System.Collections.Generic;

namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Configuración local de una plantilla de WhatsApp. Permite invocar las plantillas
    /// por un nombre lógico sin tener que conocer el id que asigna Gupshup.
    /// </summary>
    public class WhatsappTemplateE
    {
        /// <summary>Nombre lógico con el que Signio invoca la plantilla.</summary>
        public string Name { get; set; }

        /// <summary>Tenant propietario de la plantilla.</summary>
        public string Tenant { get; set; }

        /// <summary>Id (uuid) de la plantilla aprobada en Gupshup.</summary>
        public string TemplateId { get; set; }

        /// <summary>Nombre del elemento tal como quedó registrado en Gupshup.</summary>
        public string ElementName { get; set; }

        /// <summary>Código de idioma. Ej: es, es_CO, en_US.</summary>
        public string Language { get; set; }

        /// <summary>Categoría declarada en Gupshup: MARKETING, UTILITY o AUTHENTICATION.</summary>
        public string Category { get; set; }

        /// <summary>Cuerpo de la plantilla con los marcadores {{1}}, {{2}}, ... Sirve de referencia y preview.</summary>
        public string Body { get; set; }

        /// <summary>
        /// Nombres de los parámetros en el orden que espera la plantilla.
        /// Permite enviar Values por nombre en lugar de Params por posición.
        /// </summary>
        public List<string> ParamNames { get; set; }

        /// <summary>Tipo de cabecera: none, text, image, video o document.</summary>
        public string HeaderType { get; set; }

        /// <summary>URL por defecto del archivo de cabecera cuando aplica.</summary>
        public string HeaderUrl { get; set; }

        /// <summary>Nombre por defecto del archivo de cabecera cuando la cabecera es un documento.</summary>
        public string HeaderFilename { get; set; }

        /// <summary>Indica si la plantilla está habilitada para su uso.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Descripción funcional de la plantilla.</summary>
        public string Description { get; set; }

        /// <summary>Fecha de la última actualización de la configuración.</summary>
        public string UpdatedAt { get; set; }
    }
}
