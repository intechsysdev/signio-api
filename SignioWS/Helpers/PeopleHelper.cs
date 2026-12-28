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
    public static class PeopleHelper
    {
        public static string baseUrlSync = Properties.Settings.Default.BaseUrlSync;
        public static string baseUrlInfobip = Properties.Settings.Default.BaseUrlInfoBip;
        

        public static PeopleE GetPeopleId(string phone, string tokenInfobip)
        {
            var client = new RestClient($"{baseUrlInfobip}people/2/persons?phone={phone}");
            PeopleE lstResultPeople = null;
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Host", "m5gej.api.infobip.com");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", tokenInfobip);
            IRestResponse response = client.Execute(request);
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                lstResultPeople = JsonSerializer.Deserialize<PeopleE>(response.Content);
            }

            return lstResultPeople;
        }

        public static int InsertPeople(PeopleE item, string tokenInfobip)
        {
            var client = new RestClient($"{baseUrlInfobip}people/2/persons");
            int itemresponse = 0;
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Host", "m5gej.api.infobip.com");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", tokenInfobip);
            var body = JsonSerializer.Serialize(item);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                // int itemResponse = Convert.ToInt32(response.Content);
                 itemresponse = 1;
            }
            
            return itemresponse;
        }

        public static bool UpdatePeopleID(PeopleE item, string phone, string tokenInfobip)
        {
            var client = new RestClient($"{baseUrlInfobip}people/2/persons?phone={phone}");
            bool itemresponse = false;
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Host", "m5gej.api.infobip.com");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Authorization", tokenInfobip);
            var body = JsonSerializer.Serialize(item);
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                // bool itemResponse = Convert.ToBoolean(response.Content);
                itemresponse = true;
            }

            // return itemResponse;
            return itemresponse;
        }



    }
}
