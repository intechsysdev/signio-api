using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Signio.Models.Gupshup;
using Signio.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signio.API.Controllers
{
    /// <summary>
    /// Controlador para el envio de mensajes de WhatsApp a traves de Gupshup.
    /// </summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class whatsappController : ControllerBase
    {
        private readonly IGupshupService _gupshupService;

        public whatsappController(IGupshupService gupshupService)
        {
            _gupshupService = gupshupService;
        }

        /// <summary>
        /// Endpoint generico de envio de plantillas. Recibe el payload con el destino,
        /// la plantilla (TemplateId o TemplateName) y los parametros, ya sea por posicion
        /// (Params) o por nombre (Values).
        /// </summary>
        [HttpPost]
        [Route("send/template")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
        public async Task<IActionResult> SendTemplate([FromBody] GupshupTemplateRequest request)
        {
            var result = await _gupshupService.SendTemplateAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Envio masivo de una misma plantilla a varios destinos. Devuelve el resultado
        /// individual de cada envio.
        /// </summary>
        [HttpPost]
        [Route("send/template/bulk")]
        [ProducesResponseType(typeof(List<GupshupApiResult>), 200)]
        public async Task<IActionResult> SendTemplateBulk([FromBody] List<GupshupTemplateRequest> requests)
        {
            if (requests == null || requests.Count == 0)
            {
                return BadRequest(GupshupApiResult.Fail("Debe enviar al menos un registro."));
            }

            var results = new List<GupshupApiResult>();

            foreach (var request in requests)
            {
                results.Add(await _gupshupService.SendTemplateAsync(request));
            }

            return Ok(results);
        }

        /// <summary>
        /// Envio de un mensaje de texto libre. Solo aplica dentro de la ventana de
        /// sesion de 24 horas posterior al ultimo mensaje del usuario.
        /// </summary>
        [HttpPost]
        [Route("send/text")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        public async Task<IActionResult> SendText([FromBody] GupshupTextRequest request)
        {
            var result = await _gupshupService.SendTextAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Registra el opt-in de un numero en el App de Gupshup.
        /// </summary>
        [HttpPost]
        [Route("optin")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        public async Task<IActionResult> OptIn([FromBody] GupshupOptInRequest request)
        {
            var result = await _gupshupService.OptInAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Consulta la configuracion efectiva de Gupshup para un tenant: appsettings
        /// mas las variables de la compania en Seguridad.API. La ApiKey se devuelve
        /// enmascarada, solo sirve para verificar que quedo configurada.
        /// </summary>
        /// <param string="tenant"></param>
        [HttpGet]
        [Route("config/{tenant}")]
        public async Task<IActionResult> GetConfig(string tenant)
        {
            var app = await _gupshupService.GetAppSettingsAsync(tenant);

            return Ok(new
            {
                app.Tenant,
                app.CompaniaSeguridad,
                app.Enabled,
                app.DisabledReason,
                app.ConfigSeguridad,
                app.FechaSeguridad,
                app.AppId,
                app.SourceNumber,
                app.CallbackUrl,
                app.AppName,
                ApiKeyConfigurada = !string.IsNullOrWhiteSpace(app.ApiKey),
                ApiKey = Mask(app.ApiKey)
            });
        }

        private static string Mask(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return value.Length <= 4
                ? new string('*', value.Length)
                : new string('*', value.Length - 4) + value.Substring(value.Length - 4);
        }
    }
}
