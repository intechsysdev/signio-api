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
    /// <summary>
    /// Controlador para proceso de consulta de clientes para enviar mensajes de Texto 
    /// </summary>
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
        /// <summary>
        /// Listar los clientes que tienen el campo estado en null o vacio
        /// </summary>
        /// <param string="tenant"></param>   
        [HttpGet]
        [Route("GetList/{tenant}")]
        public List<OnbCreacionE> GetList(string tenant)
        {
            _creacionData.SetTenant(tenant);
            var responseJson = (Regex.Replace(Regex.Replace(JsonSerializer.Serialize(_creacionData.GetList()), Constants.MATCHPATTERN, Constants.REPLACEMENTPATTERN), Constants.MATCHPATTERNNULLS, Constants.REPLACEMENTPATTERNNULLS));
            List<OnbCreacionE> lista = _creacionData.GetList();
            return JsonSerializer.Deserialize<List<OnbCreacionE>>(responseJson);
        }
        /// <summary>
        /// Método para actualizar el campo de estado y messageId del registro con el fin
        /// de identificar los cambios de estado que tiene el mensaje luego de ser enviado por SMS.
        /// </summary>
        /// <param string="tenant"></param>  
        [HttpPut]
        [Route("UpdateState/{tenant}/{obc_compania}/{obc_codigocliente}/{obc_mensajeid}/{obc_estado}")]
        public int UpdateState(string tenant,string obc_compania, string obc_codigocliente, string obc_mensajeid, string obc_estado, string obc_numeroonbase)
        {
            _creacionData.SetTenant(tenant);
            return _creacionData.UpdateState(obc_compania, obc_codigocliente, obc_mensajeid, obc_estado,obc_numeroonbase);
        }

        /// <summary>
        /// Método para listar todos los clientes
        /// </summary>
        /// <param string="tenant"></param>  
        [HttpGet]
        [Route("GetListAll")]
        public List<OnbCreacionE> GetListAll(string tenant)
        {
            _creacionData.SetTenant(tenant);
            return _creacionData.GetListAll();
        }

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
