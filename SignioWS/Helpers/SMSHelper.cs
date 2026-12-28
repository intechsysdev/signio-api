using RestSharp;
using SignioWS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SignioWS.Helpers
{
    public static class SMSHelper
    {
        public static string baseUrl = Properties.Settings.Default.BaseUrlSync;
 
        public static SMSRespuesta SendSMS(string from, string celular, string texto, string messageId, string  tokenInfobip, string url)
        {
            SMSRespuesta itemObject = null;
            var client = new RestClient("https://m5gej.api.infobip.com/sms/2/text/advanced");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Host", "m5gej.api.infobip.com");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", tokenInfobip);
            Response item = ReturnResponse(from, celular, texto, messageId,url);
            var body = JsonSerializer.Serialize(item);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            itemObject = JsonSerializer.Deserialize<SMSRespuesta>(response.Content);
            return itemObject;
        }

        public static Response ReturnResponse(string from, string celular, string texto,string messageauto,string url) {
            Response response = new Response();
            messages message = new messages();
            List<destinations> destinations = new List<destinations>();
            string[] datanotifications = { "CLICKED" };
            // message.from = "Recamier";
            message.from = from;
            message.destinations = new List<destinations>() { new destinations { to = celular, messageId = messageauto } };
            message.text = texto;
            message.flash = false;
            message.intermediateReport = true;
            message.notifyUrl = $"{baseUrl}api/sms/advanced";
            message.notifyContentType = "application/json";
            message.callbackData = "SMS SIGNIO DELIVERED";
            message.validityPeriod = 720;
            List<messages> lstMessages = new List<messages>();
            lstMessages.Add(message);
            response.messages = lstMessages;
            response.bulkId = "recamiersignio";
            message.notifications = datanotifications;
            // tracking tracking = new tracking();
            // tracking.baseurl = url;
            // tracking.processKey = "recamiersignio";
            // tracking.track = "URL";
            // tracking.type = "SOCIAL_INVITES";
            // response.tracking = tracking;
            return response;
        }
    }
}
