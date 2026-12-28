using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signio.Models.Gupshup;
using Signio.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Signio.API.Handlers
{
    /// <summary>
    /// Al arrancar el API lee de Seguridad.API la configuracion de Gupshup de los
    /// tenants del appsettings, para que el primer envio no espere esa consulta y
    /// para dejar en el log si a alguna compania le falta una variable.
    /// No detiene el arranque: corre en segundo plano y cualquier error queda en el log.
    /// </summary>
    public class PrecargaConfigGupshup : BackgroundService
    {
        private readonly ISeguridadConfigService _seguridad;
        private readonly GupshupSettings _gupshup;
        private readonly ILogger<PrecargaConfigGupshup> _logger;

        /// <summary>Recibe el servicio que lee Seguridad.API y los tenants del appsettings.</summary>
        public PrecargaConfigGupshup(
            ISeguridadConfigService seguridad,
            IOptions<GupshupSettings> gupshup,
            ILogger<PrecargaConfigGupshup> logger)
        {
            _seguridad = seguridad;
            _gupshup = gupshup.Value;
            _logger = logger;
        }

        /// <summary>Lee la configuracion de cada compania una vez, al arrancar.</summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                var companias = (_gupshup.Apps ?? Enumerable.Empty<GupshupAppSettings>())
                    .Select(x => _gupshup.CompaniaSeguridad(x.Tenant))
                    .Append(_gupshup.CompaniaSeguridad(_gupshup.DefaultTenant))
                    .ToList();

                await _seguridad.PrecargarAsync(companias, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // El API se esta deteniendo.
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo precargar la configuracion de Gupshup desde Seguridad.API.");
            }
        }
    }
}
