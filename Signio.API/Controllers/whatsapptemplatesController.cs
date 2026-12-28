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
    /// Controlador para administrar la configuracion de las plantillas de WhatsApp.
    /// Permite dar de alta las plantillas aprobadas en Gupshup sin tener que
    /// recompilar ni tocar el appsettings.
    /// </summary>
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

        /// <summary>
        /// Lista todas las plantillas configuradas.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<WhatsappTemplateE>), 200)]
        public IActionResult GetAll()
        {
            return Ok(_templateData.GetAll());
        }

        /// <summary>
        /// Lista las plantillas configuradas para un tenant.
        /// </summary>
        /// <param string="tenant"></param>
        [HttpGet]
        [Route("{tenant}")]
        [ProducesResponseType(typeof(List<WhatsappTemplateE>), 200)]
        public IActionResult GetByTenant(string tenant)
        {
            return Ok(_templateData.GetAll(tenant));
        }

        /// <summary>
        /// Consulta una plantilla por tenant y nombre logico.
        /// </summary>
        [HttpGet]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(typeof(WhatsappTemplateE), 200)]
        [ProducesResponseType(404)]
        public IActionResult Get(string tenant, string name)
        {
            var template = _templateData.Get(tenant, name);

            return template == null ? NotFound() : Ok(template);
        }

        /// <summary>
        /// Crea o actualiza una plantilla. La clave es la combinacion de Tenant y Name.
        /// </summary>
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

        /// <summary>
        /// Crea o actualiza varias plantillas en una sola llamada.
        /// </summary>
        [HttpPost]
        [Route("bulk")]
        public IActionResult SaveRange([FromBody] List<WhatsappTemplateE> templates)
        {
            return Ok(new { Guardadas = _templateData.SaveRange(templates) });
        }

        /// <summary>
        /// Actualiza una plantilla existente identificada por tenant y nombre.
        /// </summary>
        [HttpPut]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(typeof(WhatsappTemplateE), 200)]
        [ProducesResponseType(404)]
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

        /// <summary>
        /// Elimina la configuracion local de una plantilla. No la elimina en Gupshup.
        /// </summary>
        [HttpDelete]
        [Route("{tenant}/{name}")]
        [ProducesResponseType(404)]
        public IActionResult Delete(string tenant, string name)
        {
            return _templateData.Delete(tenant, name) ? Ok(true) : NotFound();
        }

        /// <summary>
        /// Consulta en Gupshup las plantillas registradas para el App del tenant.
        /// Util para obtener los id una vez aprobadas.
        /// </summary>
        /// <param string="tenant"></param>
        [HttpGet]
        [Route("remote/{tenant}")]
        [ProducesResponseType(typeof(GupshupApiResult), 200)]
        public async Task<IActionResult> GetRemote(string tenant)
        {
            var result = await _gupshupService.GetRemoteTemplatesAsync(tenant);

            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}
