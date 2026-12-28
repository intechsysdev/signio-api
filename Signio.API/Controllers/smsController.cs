using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RestSharp;
using Signio.API.Models;
using Signio.Models;
using Signio.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Signio.API.Controllers
{
    /// <summary>
    /// Controlador WebHook para recibir las peticiones de cambios de estado de la mensajeria
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class smsController : ControllerBase
    {

        private readonly ICreacionData _creacionData;

        public smsController(ICreacionData creacionData)
        {
            _creacionData = creacionData;

        }

        /// <summary>
        /// Método Callback que se encarga de cambiar el estado del messageId enviado por SMS
        /// </summary>
        [HttpPost]
        [Route("advancedlist")]
        public IActionResult advancedlist([FromBody] Signio.Models.Results results)
        {
            List<result> ListStatus = results.results;
            ListStatus.ForEach(x =>
            {
                // Conexion del tennant con base al mensaje enviado
                _creacionData.SetTenant(x.messageId.Substring(0,2));
                // _creacionData.UpdateStateByMessageId(x.messageId, x.status.groupName.Substring(0, 1));
                if (x.callbackData == "SMS SIGNIO DELIVERED") {
                    _creacionData.UpdateStateByMessageId(x.messageId, "E");
                }
                else
                {
                    _creacionData.UpdateStateByMessageId(x.messageId, "P");
                }

            });
            return Ok(true);
        }

        [HttpPost]
        [Route("advanced")]
        public IActionResult advanced([FromBody] SMSNotifications notifications)
        {

            // Conexion del tennant con base al mensaje enviado
            _creacionData.SetTenant(notifications.messageId.Substring(0, 2));
            // _creacionData.UpdateStateByMessageId(x.messageId, x.status.groupName.Substring(0, 1));
            if (notifications.callbackData == "SMS SIGNIO DELIVERED")
            {
                _creacionData.UpdateStateByMessageId(notifications.messageId, "E");
            }
            else
            {
                _creacionData.UpdateStateByMessageId(notifications.messageId, "P");
            }

            if (notifications.notificationType == "CLICKED")
            {
                _creacionData.UpdateStateByMessageId(notifications.messageId, "O");
            }

            return Ok(true);
        }


    }
}
