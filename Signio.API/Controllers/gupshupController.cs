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
    /// <summary>Avisos que envía Gupshup: entregas, lecturas y mensajes recibidos.</summary>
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

        /// <summary>Comprobar que la dirección responde</summary>
        /// <remarks>
        /// Gupshup la consulta al registrar la dirección de avisos. Siempre responde `status` en `ok`.
        /// </remarks>
        [HttpGet]
        [Route("webhook")]
        [Route("webhook/{tenant}")]
        public IActionResult Verify(string tenant)
        {
            return Ok(new { status = "ok", tenant });
        }

        /// <summary>Recibir un aviso de Gupshup</summary>
        /// <remarks>
        /// Lo llama Gupshup. Reconoce la compañía por el nombre de la aplicación (`app`) y, si es un aviso de
        /// entrega (`message-event`), actualiza el estado del cliente:
        ///
        /// - enviado o fallido: `P`
        /// - entregado: `E`
        /// - leído: `O`
        ///
        /// Responde 200 aunque no pueda procesarlo, para que Gupshup no desactive la dirección. Revise
        /// `handled` y `detail`. Si hay un token configurado, debe llegar en el encabezado `X-Gupshup-Token` o
        /// en el parámetro `token`; si no coincide, responde 401.
        /// </remarks>
        [HttpPost]
        [Route("webhook")]
        [ProducesResponseType(typeof(GupshupWebhookResult), 200)]
        [ProducesResponseType(401)]
        public IActionResult Webhook([FromBody] GupshupWebhookEvent webhookEvent)
        {
            return Process(webhookEvent, null);
        }

        /// <summary>Recibir un aviso de Gupshup para una compañía</summary>
        /// <remarks>
        /// Funciona igual que `gupshup/webhook`, pero la compañía se toma de la dirección y no del nombre de la
        /// aplicación. Úselo cuando cada compañía registra su propia dirección en Gupshup.
        /// </remarks>
        [HttpPost]
        [Route("webhook/{tenant}")]
        [ProducesResponseType(typeof(GupshupWebhookResult), 200)]
        [ProducesResponseType(401)]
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
