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
    /// <summary>Plantillas de WhatsApp que Signio puede usar, identificadas por compañía y nombre.</summary>
    [Authorize]
    [Route("api/v1/whatsapp/templates")]
    [ApiController]
    public class whatsapptemplatesController : ControllerBase
    {
        private readonly IWhatsappTemplateData _templateData;
        private readonly IGupshupService _gupshupService;

        public whatsapptemplatesController(IWhatsappTemplateData templateData, IGupshupService gupshupService)
        {
            _templateData = templateData;
            _gupshupService = gupshupService;
        }

        /// <summary>Listar todas las plantillas</summary>
        /// <remarks>
        /// Devuelve las plantillas configuradas en Signio, de todas las compañías.
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(List<WhatsappTemplateE>), 200)]
        public IActionResult GetAll()
        {
            return Ok(_templateData.GetAll());
        }

        /// <summary>Listar las plantillas de una compañía</summary>
        /// <remarks>
        /// Devuelve las plantillas configuradas para la compañía. No incluye las generales, que no tienen
        /// compañía.
        /// </remarks>
        [HttpGet]
        [Route("{tenant}")]
        [ProducesResponseType(typeof(List<WhatsappTemplateE>), 200)]
        public IActionResult GetByTenant(string tenant)
        {
            return Ok(_templateData.GetAll(tenant));
        }

        /// <summary>Consultar una plantilla</summary>
        /// <remarks>
        /// Busca la plantilla de la compañía. Si no la tiene, devuelve la general que lleve ese nombre.
        /// </remarks>
        [HttpGet]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(typeof(WhatsappTemplateE), 200)]
        [ProducesResponseType(404)]
        public IActionResult Get(string tenant, string name)
        {
            var template = _templateData.Get(tenant, name);

            return template == null ? NotFound() : Ok(template);
        }

        /// <summary>Crear o reemplazar una plantilla</summary>
        /// <remarks>
        /// Si ya hay una con la misma compañía y el mismo nombre, la reemplaza completa.
        ///
        /// Primero hay que crearla en Gupshup y esperar su aprobación. Aquí se registra su `templateId` para
        /// poder usarla por nombre.
        /// </remarks>
        [HttpPost]
        [ProducesResponseType(typeof(WhatsappTemplateE), 200)]
        [ProducesResponseType(400)]
        public IActionResult Save([FromBody] WhatsappTemplateE template)
        {
            if (template == null || string.IsNullOrWhiteSpace(template.Name))
            {
                return BadRequest("El nombre de la plantilla es obligatorio.");
            }

            return Ok(_templateData.Save(template));
        }

        /// <summary>Crear o reemplazar varias plantillas</summary>
        /// <remarks>
        /// Hace lo mismo que crear una, para una lista. Omite las que no tengan nombre. Devuelve en `guardadas`
        /// cuántas registró.
        /// </remarks>
        [HttpPost]
        [Route("bulk")]
        public IActionResult SaveRange([FromBody] List<WhatsappTemplateE> templates)
        {
            return Ok(new { Guardadas = _templateData.SaveRange(templates) });
        }

        /// <summary>Actualizar una plantilla</summary>
        /// <remarks>
        /// Reemplaza la plantilla completa: envíe todos los campos, no solo los que cambian. La compañía y el
        /// nombre se toman de la dirección.
        /// </remarks>
        [HttpPut]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(typeof(WhatsappTemplateE), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(typeof(string), 400)]
        public IActionResult Update(string tenant, string name, [FromBody] WhatsappTemplateE template)
        {
            if (template == null)
            {
                return BadRequest("El cuerpo de la solicitud es obligatorio.");
            }

            if (_templateData.Get(tenant, name) == null)
            {
                return NotFound();
            }

            template.Tenant = tenant;
            template.Name = name;

            return Ok(_templateData.Save(template));
        }

        /// <summary>Quitar una plantilla de Signio</summary>
        /// <remarks>
        /// Signio deja de reconocerla, pero **sigue existiendo en Gupshup**.
        /// </remarks>
        [HttpDelete]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(404)]
        [ProducesResponseType(typeof(bool), 200)]
        public IActionResult Delete(string tenant, string name)
        {
            return _templateData.Delete(tenant, name) ? Ok(true) : NotFound();
        }

        /// <summary>Consultar las plantillas que hay en Gupshup</summary>
        /// <remarks>
        /// Trae las plantillas de la cuenta de la compañía directamente de Gupshup, con su estado de
        /// aprobación. Sirve para copiar el `templateId`. La lista viene como texto JSON en `rawResponse`.
        /// </remarks>
        [HttpGet]
        [Route("remote/{tenant}")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        [ProducesResponseType(typeof(GupshupApiResult), 400)]
        public async Task<IActionResult> GetRemote(string tenant)
        {
            var result = await _gupshupService.GetRemoteTemplatesAsync(tenant);

            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
