namespace Signio.Models.Gupshup
{
    /// <summary>
    /// Conexion con Seguridad.API para leer la configuracion por compania
    /// (seccion "Seguridad" del appsettings.json). De ahi salen los datos de
    /// Gupshup: WHASTAPPAPI, WHASTAPPPHONE, WHASTAPPID y ENVIARWHASTAPP.
    /// </summary>
    public class SeguridadSettings
    {
        /// <summary>Url base de Seguridad.API. Ej: https://eva.recamier.com:8471/ </summary>
        public string Url { get; set; }

        /// <summary>Juego de variables a leer: true = produccion, false = pruebas.</summary>
        public bool IsProd { get; set; } = true;

        /// <summary>Minutos que se reutiliza la configuracion leida antes de volver a pedirla.</summary>
        public int CacheMinutes { get; set; } = 10;

        /// <summary>Timeout en segundos de la consulta a Seguridad.API.</summary>
        public int TimeoutSeconds { get; set; } = 15;

        /// <summary>Si esta vacia la Url no se consulta Seguridad y solo cuenta el appsettings.</summary>
        public bool Habilitado => !string.IsNullOrWhiteSpace(Url);
    }
}
