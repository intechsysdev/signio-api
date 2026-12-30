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
    /// <summary>Envío de mensajes de WhatsApp por medio de Gupshup.</summary>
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

        /// <summary>Enviar una plantilla</summary>
        /// <remarks>
        /// Envía una plantilla aprobada a un número. Es la forma de escribirle a alguien que no ha escrito
        /// antes.
        ///
        /// 1. Indique la plantilla con `templateName` (el nombre configurado en Signio) o con `templateId` (el que asigna Gupshup).
        /// 2. Envíe los datos en orden con `params`, o por nombre con `values`.
        /// 3. Para que Signio siga la entrega, incluya `compania` y `codigoCliente`.
        ///
        /// ```json
        /// {
        ///   "tenant": "RE",
        ///   "destination": "573001234567",
        ///   "templateName": "onboarding_inicio",
        ///   "values": {
        ///     "nombrecliente": "Ana Pérez",
        ///     "urlformulario": "https://ejemplo.com/formulario"
        ///   }
        /// }
        /// ```
        ///
        /// Una respuesta con `success` en `true` significa que Gupshup aceptó el mensaje, no que ya se entregó.
        /// Si algo falla, responde 400 con el motivo en `errorMessage`.
        /// </remarks>
        [HttpPost]
        [Route("send/template")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
        public async Task<IActionResult> SendTemplate([FromBody] GupshupTemplateRequest request)
        {
            var result = await _gupshupService.SendTemplateAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Enviar plantillas a varios números</summary>
        /// <remarks>
        /// Recibe una lista de envíos con el mismo formato de `send/template` y los procesa uno por uno.
        ///
        /// Responde 200 aunque alguno falle: revise `success` en cada resultado. Vienen en el mismo orden en
        /// que se enviaron.
        /// </remarks>
        [HttpPost]
        [Route("send/template/bulk")]
        [ProducesResponseType(typeof(List<GupshupApiResult>), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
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

        /// <summary>Enviar un texto libre</summary>
        /// <remarks>
        /// Solo funciona si la persona escribió en las últimas 24 horas. Fuera de ese plazo WhatsApp no lo
        /// entrega: use una plantilla.
        /// </remarks>
        [HttpPost]
        [Route("send/text")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
        public async Task<IActionResult> SendText([FromBody] GupshupTextRequest request)
        {
            var result = await _gupshupService.SendTextAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Registrar que una persona aceptó recibir mensajes</summary>
        /// <remarks>
        /// Marca el número como autorizado en Gupshup. Hágalo solo si la persona ya dio su autorización.
        /// </remarks>
        [HttpPost]
        [Route("optin")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
        public async Task<IActionResult> OptIn([FromBody] GupshupOptInRequest request)
        {
            var result = await _gupshupService.OptInAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Revisar la configuración de WhatsApp de una compañía</summary>
        /// <remarks>
        /// Muestra con qué número y qué aplicación se enviarían los mensajes, y si está habilitada. Si no lo
        /// está, el motivo viene en `disabledReason`. Es lo primero que conviene mirar cuando un envío falla.
        ///
        /// De la llave solo se ven los últimos cuatro caracteres.
        /// </remarks>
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
