using IBM.Data.Db2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestSharp;
using Signio.DataBase;
using Signio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Signio.Services
{
    public interface ICreacionData {
        List<OnbCreacionE> GetList();
        int UpdateState(string obc_compania, string obc_codigocliente,  string obc_mensajeid, string obc_estado, string obc_numeroonbase);
        List<OnbCreacionE> GetListAll();
        public int UpdateStateByMessageId(string obc_mensajeid, string estado);
        public void SetTenant(string tenant);
        Results FindLogMessage(string messageId);

    }
    public class CreacionData : IDisposable,ICreacionData
    {
        private ApplicationDbContext _context = null;
        private string _connection;
        private readonly ConnectionStrings _connectionStrings;
        
        public CreacionData(IOptions<ConnectionStrings> settings)
        {
            _connectionStrings = settings.Value;
        }

        #region Implementación Dispose
        bool disposed = false;

        // Public implementation of Dispose pattern callable by consumers.
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        // Protected implementation of Dispose pattern.
        protected virtual void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                _context?.Dispose();
            }

            // Free any unmanaged objects here.
            //
            disposed = true;
        }
        #endregion

        public List<OnbCreacionE> GetList()
        {
            List<OnbCreacionE> lstResult = null;
            try
            {
                // AsQueryable evita la ambiguedad entre Queryable.Where y el nuevo
                // AsyncEnumerable.Where que incorpora .NET 10.
                lstResult = _context.onb_creacion.AsQueryable().Where(x => x.obc_estado == null || x.obc_estado.Trim() == string.Empty).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return lstResult;
        }

        public List<OnbCreacionE> GetListAll()
        {
            List<OnbCreacionE> lstResult = null;
            try
            {
                lstResult = _context.onb_creacion.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return lstResult;
        }

        public int UpdateState(string obc_compania, string obc_codigocliente,  string obc_mensajeid, string obc_estado, string obc_numeroonbase)
        {
            int result = 0;
            try
            {
                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "Select * FROM onb_creacion WHERE obc_compania = '" + obc_compania + "' AND obc_codigocliente = '" + obc_codigocliente + "'";

                    _context.Database.OpenConnection();
                    using (var resultCommand = command.ExecuteReader())
                    {
                        if (resultCommand.HasRows)
                        {
                            var commandText = "UPDATE onb_creacion SET obc_estado = @obc_estado, obc_numeroonbase = @obc_numeroonbase,obc_mensajeid = @obc_mensajeid " +
                                "WHERE obc_compania =  @obc_compania AND obc_codigocliente =  @obc_codigocliente ";

                            result = _context.Database.ExecuteSqlRaw(commandText,
                                 new DB2Parameter("obc_estado", obc_estado),
                                 new DB2Parameter("obc_numeroonbase", obc_numeroonbase),
                                 new DB2Parameter("obc_mensajeid", obc_mensajeid),
                                 new DB2Parameter("obc_compania", obc_compania),
                                 new DB2Parameter("obc_codigocliente", obc_codigocliente)
                                 );
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result = 0;
            }


            return result;
        }

        public int UpdateStateByMessageId(string obc_mensajeid, string obc_estado)
        {
            int result = 0;
            try
            {
                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = "Select * FROM onb_creacion WHERE obc_mensajeid = '" + obc_mensajeid + "'";

                    _context.Database.OpenConnection();
                    using (var resultCommand = command.ExecuteReader())
                    {
                        if (resultCommand.HasRows)
                        {
                            var commandText = "UPDATE onb_creacion SET obc_estado = @obc_estado " +
                                "WHERE obc_mensajeid =  @obc_mensajeid ";

                            result = _context.Database.ExecuteSqlRaw(commandText,
                                 new DB2Parameter("obc_estado", obc_estado),
                                 new DB2Parameter("obc_mensajeid", obc_mensajeid)
                                 );
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                result = 0;
            }


            return result;
        }

        public void SetTenant(string tenant)
        {
            switch (tenant)
            {
                case "RE":
                    _connection = _connectionStrings.ConnectionString_RE;
                    break;
                case "KR":
                    _connection = _connectionStrings.ConnectionString_KR;
                    break;
                case "DD":
                    _connection = _connectionStrings.ConnectionString_DD;
                    break;
                case "LA":
                    _connection = _connectionStrings.ConnectionString_LA;
                    break;
                case "PR":
                    _connection = _connectionStrings.ConnectionString_PR;
                    break;
                default:
                    _connection = _connectionStrings.DefaultConnection;
                    break;
            }
            _context = new ApplicationDbContext(_connection);

        }

        public Results FindLogMessage(string messageId)
        {
            Results lstResult = null;
            var client = new RestClient($"https://m5gej.api.infobip.com/sms/1/logs?messageId={messageId}&limit=1");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Host", "m5gej.api.infobip.com");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Authorization", AutorizacionInfobip());
            request.AddHeader("Accept", "application/json");
            IRestResponse response = client.Execute(request);
            lstResult = JsonSerializer.Deserialize<Results>(response.Content);
            return lstResult;
        }

        /// <summary>
        /// Autorizacion de Infobip. El token no va en el codigo: se toma del mismo
        /// Data/ConfigCompanias.json que usa GetListConfig (primera compañia que lo tenga).
        /// </summary>
        private static string AutorizacionInfobip()
        {
            using var config = JsonDocument.Parse(System.IO.File.ReadAllText("Data/ConfigCompanias.json"));
            foreach (var compania in config.RootElement.EnumerateArray())
            {
                if (compania.TryGetProperty("TokenInfobip", out var valor) && !string.IsNullOrWhiteSpace(valor.GetString()))
                {
                    var token = valor.GetString().Trim();
                    return token.StartsWith("App ", StringComparison.OrdinalIgnoreCase) ? token : "App " + token;
                }
            }
            throw new InvalidOperationException("Falta TokenInfobip en Data/ConfigCompanias.json");
        }
    }
}
