using System.Collections.Generic;

namespace Signio.API.Documentacion
{
    /// <summary>
    /// Orden, tema y nombre visible de cada controlador en la documentación. Un
    /// controlador que no esté aquí no se pierde: sale al final, en "Otros".
    /// </summary>
    public static class CatalogoModulos
    {
        public const string GrupoPorDefecto = "Otros";

        public record Modulo(string Controlador, string Nombre);

        public static readonly IReadOnlyList<(string Grupo, Modulo[] Modulos)> Grupos = new[]
        {
            ("Vinculación de clientes", new Modulo[]
            {
                new("Creacion", "Clientes por vincular"),
                new("sms", "Avisos de SMS"),
            }),
            ("WhatsApp", new Modulo[]
            {
                new("whatsapp", "Envío de mensajes"),
                new("whatsapptemplates", "Plantillas"),
                new("gupshup", "Avisos de Gupshup"),
            }),
        };
    }
}
