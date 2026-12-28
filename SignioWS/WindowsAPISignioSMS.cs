using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.ServiceProcess;
using System.Text.Json;
using System.Timers;
using System.Web;
using RestSharp;
using SignioWS.Helpers;
using SignioWS.Models;

namespace SignioWS
{
    public partial class WindowsAPISignio : ServiceBase
    {
        public double timeSchedule = Convert.ToDouble(Properties.Settings.Default.TimeSchedule);

        /// <summary>
        /// Configuracion para Compañia y URL Signio correspondiente
        /// Se debe indicar cada compañia y url por medio de (;) y para agregar una nueva
        /// se debe separar por (,) 
        /// ejm: company1;urlbase1,company2;urlbase2
        /// </summary>
        public static string companiaString = Properties.Settings.Default.Compania;
        public static string tokenSignio = Properties.Settings.Default.TokenSignio;
        public static string smsInit = Properties.Settings.Default.SMSInit;
        Timer timer = new Timer();
        public WindowsAPISignio()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            WriteLogFile("Inicializando Servicio...");
            timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
            timer.Interval = timeSchedule;
            timer.Enabled = true;
        }

        private void OnElapsedTime(object source, ElapsedEventArgs e)
        {

            string[] arrayCompanias = companiaString.Split(',');
            foreach (var itemCompania in arrayCompanias)
            {

                string company = itemCompania.Split(';')[0];
                string companyUrlSignio = itemCompania.Split(';')[1];
                WriteLogFile($"Inicio Compañia: {company}");
                WriteLogFile($"Consultando data");
                List<OnbCreacionE> lstResult = null;
                try
                {
                    lstResult = IbesHelper.GetList(company).Take(1).ToList();
                    if (lstResult.Count > 0)
                    {
                        string textoParametros = "";

                        foreach (var item in lstResult)
                        {
                            //item.obc_celular = "3116500501";
                            string messageId = $"{item.obc_compania}{item.obc_codigocliente}{DateTime.Now.ToString("dd M  h mm")}";
                            textoParametros = $"?obc_compania={item.obc_compania}&obc_codigocliente={item.obc_codigocliente}&obc_tipopersona={item.obc_tipopersona}&obc_tipoidentificacion={item.obc_tipoidentificacion}&obc_identificacion={item.obc_identificacion}&obc_nombrecliente={item.obc_nombrecliente}&obc_contacto={item.obc_contacto}&obc_region={item.obc_region}&obc_canal={item.obc_canal}&obc_emaillgerente={item.obc_emailgerente}&obc_emaillvendedor={item.obc_emailvendedor}&obc_emailcliente={item.obc_emailcliente}&obc_origen={item.obc_origen}&obc_celular={item.obc_celular}&obc_fechacreacion={item.obc_fechacreacion}&obc_tiposolicitud={item.obc_tiposolicitud}&obc_messageId={messageId.Replace(" ", "")}";
                            string urlEncode = $"{smsInit}{Environment.NewLine}{companyUrlSignio}{tokenSignio}{textoParametros.Replace(" ", "%20")}";
                            WriteLogFile("Enviando SMS:" + item.obc_celular);
                            WriteLogFile("Url Encode: " + urlEncode);
                            WriteLogFile("Generando MessageId: " + messageId);

                            switch (company)
                            {
                                case "RE":
                                    item.obc_celular = $"+57{item.obc_celular}";
                                    break;
                                case "DD":
                                    item.obc_celular = $"+51{item.obc_celular}";
                                    break;
                                case "LA":
                                    item.obc_celular = $"+593{item.obc_celular}";
                                    break;
                                case "KR":
                                    item.obc_celular = $"+1{item.obc_celular}";
                                    break;
                                default:
                                    item.obc_celular = $"+57{item.obc_celular}";
                                    break;
                            }

                            SMSRespuesta result = SMSHelper.SendSMS(item.obc_celular, urlEncode, messageId.Replace(" ", ""));
                            WriteLogFile("Resultado SMS:" + item.obc_celular + " MessageId: " + result.messages.FirstOrDefault().messageId);
                            WriteLogFile("Actualizando Registro IBES");
                            int resultUpdate = IbesHelper.UpdateState(company, item.obc_compania, item.obc_codigocliente, result.messages.FirstOrDefault().messageId,  result.messages.FirstOrDefault().status.groupName.Substring(0,1));
                            WriteLogFile("Resultado Registro IBES: " + resultUpdate);
                        }
                    }
                }
                catch (Exception ex)
                {

                    WriteLogFile($"Excepcion:: {ex.Message}");
                }
            }


        }

        protected override void OnStop()
        {
            WriteLogFile("Servicios Pausado");
        }

        public void WriteLogFile(string message)
        {
            StreamWriter sw = null;
            sw = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "\\LogFile.txt", true);
            sw.WriteLine($"{DateTime.Now.ToString()} : {message}");
            sw.Flush();
            sw.Close();
        }


    }
}
