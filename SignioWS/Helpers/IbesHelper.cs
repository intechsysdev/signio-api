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
    public static class IbesHelper
    {
        public static string baseUrl = Properties.Settings.Default.BaseUrlSync;
        public static string userName = Properties.Settings.Default.UserName;
        public static string password = Properties.Settings.Default.Password;
       
        public static List<OnbCreacionE> GetList(string tenant)
        {
            List<OnbCreacionE> lstResult = null;
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes($"{userName}:{password}");
            string token = Convert.ToBase64String(plainTextBytes);

            var client = new RestClient($"{baseUrl}api/v1/Creacion/GetList/{tenant}");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Basic {token}");
            IRestResponse response = client.Execute(request);
            lstResult = JsonSerializer.Deserialize<List<OnbCreacionE>>(response.Content);
            return lstResult;
        }

        public static int UpdateState(string tenant, string obc_compania, string obc_codigocliente, string obc_mensajeid, string obc_estado)
        {
            int result = 0;
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes($"{userName}:{password}");
            string token = Convert.ToBase64String(plainTextBytes);

            var client = new RestClient($"{baseUrl}api/v1/Creacion/UpdateState/{tenant}/{obc_compania}/{obc_codigocliente}/{obc_mensajeid}/{obc_estado}");
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Authorization", $"Basic {token}");
            IRestResponse response = client.Execute(request);
            result = Convert.ToInt32(response.Content);
            return result;
        }

        public static ConfigCompanyE GetListConfig(string tenant)
        {
            ConfigCompanyE lstResult = null;
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes($"{userName}:{password}");
            string token = Convert.ToBase64String(plainTextBytes);

            var client = new RestClient($"{baseUrl}api/v1/Creacion/GetListConfig/{tenant}");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", $"Basic {token}");
            IRestResponse response = client.Execute(request);
            lstResult = JsonSerializer.Deserialize<ConfigCompanyE>(response.Content);
            return lstResult;
        }

    }
}
