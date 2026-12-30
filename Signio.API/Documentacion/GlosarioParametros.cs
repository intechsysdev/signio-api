#nullable enable
using System;
using System.Collections.Generic;

namespace Signio.API.Documentacion
{
    /// <summary>
    /// Qué significa cada parámetro de ruta o consulta. Para describir uno distinto
    /// en un controlador, use la clave "Controlador.parametro"; un comentario
    /// &lt;param&gt; en la acción tiene prioridad sobre este glosario.
    /// </summary>
    public static class GlosarioParametros
    {
        public record Entrada(string Descripcion, string? Ejemplo = null);

        private static readonly Dictionary<string, Entrada> Entradas = new(StringComparer.OrdinalIgnoreCase)
        {
            ["tenant"] = new("Código de la compañía: `RE` Recamier, `DD` Dermodis, `LA` Lansey, `KR` Keramer.", "RE"),
            ["obc_compania"] = new("Compañía del registro del cliente, tal como viene en `Creacion/GetList`."),
            ["obc_codigocliente"] = new("Código del cliente."),
            ["obc_mensajeid"] = new("Identificador del mensaje enviado."),
            ["obc_estado"] = new("Estado del cliente: `P` enviado, `E` entregado, `O` abierto."),
            ["obc_numeroonbase"] = new("Número de la solicitud en OnBase, si ya lo tiene."),
            ["name"] = new("Nombre de la plantilla en Signio.", "onboarding_inicio"),
        };

        public static Entrada? Buscar(string? controlador, string? parametro) =>
            Entradas.TryGetValue($"{controlador}.{parametro}", out var propia) ? propia
            : Entradas.TryGetValue(parametro ?? "", out var general) ? general
            : null;
    }
}
