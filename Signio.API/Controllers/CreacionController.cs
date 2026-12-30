using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Signio.API.Models;
using Signio.API.Models.Data;
using Signio.Models;
using Signio.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Signio.API.Controllers
{
    /// <summary>Clientes por vincular: a quién se le envía la invitación y en qué va.</summary>
    [Authorize]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CreacionController : ControllerBase
    {
        private readonly ICreacionData _creacionData;
        private readonly SecuritySettings _securityStrings;
        public CreacionController(ICreacionData creacionData, IOptions<SecuritySettings> securityStrings) {
            _creacionData = creacionData;
            _securityStrings = securityStrings.Value;
        }
        /// <summary>Listar los clientes pendientes de invitación</summary>
        /// <remarks>
        /// Devuelve los clientes que todavía no tienen estado, es decir, a los que no se les ha enviado nada.
        /// Los espacios repetidos se quitan y los campos vacíos llegan como `""`.
        ///
        /// El servicio de envíos la consulta en cada ciclo.
        /// </remarks>
        [HttpGet]
        [Route("GetList/{tenant}")]
        public List<OnbCreacionE> GetList(string tenant)
        {
            _creacionData.SetTenant(tenant);
            var responseJson = (Regex.Replace(Regex.Replace(JsonSerializer.Serialize(_creacionData.GetList()), Constants.MATCHPATTERN, Constants.REPLACEMENTPATTERN), Constants.MATCHPATTERNNULLS, Constants.REPLACEMENTPATTERNNULLS));
            List<OnbCreacionE> lista = _creacionData.GetList();
            return JsonSerializer.Deserialize<List<OnbCreacionE>>(responseJson);
        }
        /// <summary>Guardar el envío y el estado de un cliente</summary>
        /// <remarks>
        /// Guarda el identificador del mensaje y el estado del cliente. Con ese identificador se reconocen
        /// después los avisos de entrega.
        ///
        /// Estados:
        ///
        /// - `P`: enviado, pendiente de entrega.
        /// - `E`: entregado.
        /// - `O`: abierto.
        ///
        /// Devuelve las filas actualizadas. `0` significa que no encontró al cliente **o** que hubo un error al
        /// guardar.
        /// </remarks>
        [HttpPut]
        [Route("UpdateState/{tenant}/{obc_compania}/{obc_codigocliente}/{obc_mensajeid}/{obc_estado}")]
        public int UpdateState(string tenant,string obc_compania, string obc_codigocliente, string obc_mensajeid, string obc_estado, string obc_numeroonbase)
        {
            _creacionData.SetTenant(tenant);
            return _creacionData.UpdateState(obc_compania, obc_codigocliente, obc_mensajeid, obc_estado,obc_numeroonbase);
        }

        /// <summary>Listar todos los clientes</summary>
        /// <remarks>
        /// Devuelve todos los clientes de la compañía, con cualquier estado. Puede ser una respuesta grande.
        /// </remarks>
        [HttpGet]
        [Route("GetListAll")]
        public List<OnbCreacionE> GetListAll(string tenant)
        {
            _creacionData.SetTenant(tenant);
            return _creacionData.GetListAll();
        }

        /// <summary>Consultar la configuración de envío de una compañía</summary>
        /// <remarks>
        /// Devuelve el remitente, los textos del mensaje, el canal (`canalEnvio`: `SMS`, `WHATSAPP` o `AMBOS`)
        /// y la plantilla de WhatsApp.
        ///
        /// Incluye los tokens de los proveedores: no la muestre ni la guarde en registros. Responde 204 si la
        /// compañía no está configurada.
        /// </remarks>
        [HttpGet]
        [Route("GetListConfig/{tenant}")]
        public ConfigCompanyE GetListConfig(string tenant)
        {
            string jsonString = System.IO.File.ReadAllText("Data/ConfigCompanias.json");
            List<ConfigCompanyE> lstSliders = JsonSerializer.Deserialize<List<ConfigCompanyE>>(jsonString);

            return lstSliders.Where(x=>x.Tenant == tenant).FirstOrDefault();
        }
    }
}
