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
    /// <summary>Avisos del proveedor de SMS (Infobip) sobre los mensajes enviados.</summary>
    [Route("api/[controller]")]
    [ApiController]
    public class smsController : ControllerBase
    {

        private readonly ICreacionData _creacionData;

        public smsController(ICreacionData creacionData)
        {
            _creacionData = creacionData;

        }

        /// <summary>Recibir la entrega de varios SMS</summary>
        /// <remarks>
        /// Lo llama Infobip con una lista de resultados. Por cada uno busca al cliente por `messageId` y cambia
        /// su estado: `E` si `callbackData` es `SMS SIGNIO DELIVERED`; si no, `P`.
        ///
        /// Las dos primeras letras de `messageId` deben ser el código de la compañía.
        /// </remarks>
        [HttpPost]
        [Route("advancedlist")]
        [ProducesResponseType(typeof(bool), 200)]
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

        /// <summary>Recibir el aviso de un SMS</summary>
        /// <remarks>
        /// Lo llama Infobip con un solo aviso. Cambia el estado igual que `sms/advancedlist` y, además, lo deja
        /// en `O` si el cliente abrió el enlace (`notificationType` en `CLICKED`).
        ///
        /// Las dos primeras letras de `messageId` deben ser el código de la compañía.
        /// </remarks>
        [HttpPost]
        [Route("advanced")]
        [ProducesResponseType(typeof(bool), 200)]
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
