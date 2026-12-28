using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Signio.Models.Gupshup;
using Signio.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Signio.API.Controllers
{
    /// <summary>
    /// Controlador WebHook que recibe los eventos que envia Gupshup: cambios de estado
    /// de los mensajes de WhatsApp y mensajes entrantes de los usuarios.
    /// </summary>
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class gupshupController : ControllerBase
    {
        private readonly IGupshupService _gupshupService;
        private readonly GupshupSettings _settings;
        private readonly ILogger<gupshupController> _logger;

        public gupshupController(
            IGupshupService gupshupService,
            IOptions<GupshupSettings> settings,
            ILogger<gupshupController> logger)
        {
            _gupshupService = gupshupService;
            _settings = settings.Value;
            _logger = logger;
        }

        /// <summary>
        /// Verificacion de la url del webhook. Gupshup consulta este endpoint al
        /// registrar el callback en el App.
        /// </summary>
        [HttpGet]
        [Route("webhook")]
        [Route("webhook/{tenant}")]
        public IActionResult Verify(string tenant)
        {
            return Ok(new { status = "ok", tenant });
        }

        /// <summary>
        /// Recibe los eventos de Gupshup. El tenant se resuelve por el nombre del App
        /// que viene en el evento, usando el mapeo configurado en appsettings.
        /// </summary>
        [HttpPost]
        [Route("webhook")]
        public IActionResult Webhook([FromBody] GupshupWebhookEvent webhookEvent)
        {
            return Process(webhookEvent, null);
        }

        /// <summary>
        /// Recibe los eventos de Gupshup forzando el tenant por ruta. Se usa cuando
        /// cada tenant registra su propia url de callback en Gupshup.
        /// </summary>
        /// <param string="tenant"></param>
        [HttpPost]
        [Route("webhook/{tenant}")]
        public IActionResult Webhook(string tenant, [FromBody] GupshupWebhookEvent webhookEvent)
        {
            return Process(webhookEvent, tenant);
        }

        private IActionResult Process(GupshupWebhookEvent webhookEvent, string tenant)
        {
            if (!_gupshupService.IsValidWebhookToken(ReadToken()))
            {
                _logger.LogWarning("Webhook de Gupshup rechazado por token invalido.");
                return Unauthorized();
            }

            try
            {
                var result = _gupshupService.ProcessWebhook(webhookEvent, tenant);

                _logger.LogInformation(
                    "Webhook Gupshup. Tenant: {Tenant}, Evento: {EventType}, MessageId: {MessageId}, Estado: {State}, Detalle: {Detail}",
                    result.Tenant, result.EventType, result.MessageId, result.MappedState, result.Detail);

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Gupshup reintenta y puede deshabilitar el callback ante respuestas de error,
                // por eso el webhook siempre responde 200 y el fallo queda en el log.
                _logger.LogError(ex, "Error procesando el webhook de Gupshup.");

                return Ok(new GupshupWebhookResult
                {
                    Handled = false,
                    EventType = webhookEvent?.type,
                    Detail = ex.Message
                });
            }
        }

        private string ReadToken()
        {
            var header = string.IsNullOrWhiteSpace(_settings.WebhookTokenHeader)
                ? "X-Gupshup-Token"
                : _settings.WebhookTokenHeader;

            if (Request.Headers.TryGetValue(header, out var headerValue))
            {
                return headerValue.ToString();
            }

            return Request.Query.TryGetValue("token", out var queryValue) ? queryValue.ToString() : null;
        }
    }
}
