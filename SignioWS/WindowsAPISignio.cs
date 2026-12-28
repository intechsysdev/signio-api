using System;
using System.Collections.Generic;
using System.Globalization;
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
        public static string fromSMS = "";
        public static string tokenSignio = "";
        public static string URLSignio = "";
        public static string tokenInfobip = "";
        public static string smsInit = "";
        public static string smsFin = "";


        public static string flowInfobip = Properties.Settings.Default.FlowInfobip;

        Timer timer = new Timer();
        
        public WindowsAPISignio()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {

            //#if DEBUG
            // WriteLogFile("Inicializando Debug...");
            // TestService();
            // #else
               WriteLogFile("Inicializando Servicio...");
                timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
                timer.Interval = timeSchedule;
                timer.Enabled = true;
            // #endif
        }


        private void OnElapsedTime(object source, ElapsedEventArgs e)
        //private void TestService()
        {


            string[] arrayCompanias = companiaString.Split(',');
            foreach (var itemCompania in arrayCompanias)
            {
                /// <summary>
                /// Se recorre todas las compañias para consultar en el API la configuración de cada una.
                /// </summary>
                ConfigCompanyE itemConfig = IbesHelper.GetListConfig(itemCompania);

                // WriteLogFile($"Obteniendo Configuracion: {JsonSerializer.Serialize(itemConfig)}");

                string tenantid = itemCompania;
                string companyUrlSignio = itemConfig.urlSignio;
                fromSMS = itemConfig.fromSMS;
                tokenSignio = itemConfig.tokenSignio;
                tokenInfobip = $"App {itemConfig.tokenInfobip}";
                smsInit = itemConfig.mensajeInicio;
                smsFin = itemConfig.mensajeFin;

                List<OnbCreacionE> lstResult = null;

                string datacountry = "";


                if (flowInfobip == "false")
                {

                    try
                    {
                        lstResult = IbesHelper.GetList(tenantid).Take(1).ToList();
                        if (lstResult.Count > 0)
                        {

                            WriteLogFile($"Procesando Sms");
                            WriteLogFile($"Cantidad Personas Obtenidas: {lstResult.Count} ");

                            string textoParametros = "";
                            string linkurl = "";

                            foreach (var item in lstResult)
                            {

                                int datanumbermessage = RandomHelper.RandomNumber(1, 999999999);
                                string numbermessagedata = tenantid + item.obc_codigocliente + datanumbermessage.ToString();

                                DateTime date_obc_fechacreacion = Convert.ToDateTime(item.obc_fechacreacion);
                                item.obc_fechacreacion = date_obc_fechacreacion.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

                                textoParametros = $"?obc_compania={item.obc_compania.Trim()}&obc_codigocliente={item.obc_codigocliente.Trim()}&obc_tipopersona={item.obc_tipopersona.Trim()}&obc_tipoidentificacion={item.obc_tipoidentificacion.Trim()}&obc_identificacion={item.obc_identificacion.Trim()}&obc_nombrecliente={item.obc_nombrecliente.Trim()}&obc_contacto={item.obc_contacto.Trim()}&obc_region={item.obc_region.Trim()}&obc_canal={item.obc_canal.Trim()}&obc_emaillgerente={item.obc_emailgerente}&obc_emaillvendedor={item.obc_emailvendedor.Trim()}&obc_emailcliente={item.obc_emailcliente.Trim()}&obc_origen={item.obc_origen.Trim()}&obc_celular={item.obc_celular.Trim()}&obc_fechacreacion={item.obc_fechacreacion}&obc_tiposolicitud={item.obc_tiposolicitud.Trim()}&obc_messageId={numbermessagedata}";
                                linkurl = $"{companyUrlSignio}{tokenSignio}{textoParametros.Replace(" ", "%20")}";

                                // string urlEncode = $"{smsInit}{Environment.NewLine}{companyUrlSignio}{tokenSignio}{textoParametros.Replace(" ", "%20")}{Environment.NewLine}{smsFin}";
                                string urlEncode = $"{smsInit}{Environment.NewLine}{linkurl}{Environment.NewLine}{smsFin}";
                                WriteLogFile($"Canal de envio {tenantid}: {itemConfig.Canal}");
                                WriteLogFile("Url Encode: " + urlEncode);
                                //WriteLogFile("Generando MessageId: " + messageId);
                                WriteLogFile("Generando MessageId: " + numbermessagedata);


                                switch (item.obc_compania)
                                {
                                    case "RE":
                                        item.obc_celular = $"57{item.obc_celular}";
                                        break;
                                    case "DD":
                                        item.obc_celular = $"51{item.obc_celular}";
                                        break;
                                    case "LA":
                                        item.obc_celular = $"593{item.obc_celular}";
                                        break;
                                    case "KR":
                                        item.obc_celular = $"1{item.obc_celular}";
                                        break;
                                    default:
                                        item.obc_celular = $"57{item.obc_celular}";
                                        break;
                                }
                                
                                // Canal por compañia: CanalEnvio en Data/ConfigCompanias.json del API
                                // (SMS por defecto, WHATSAPP o AMBOS).
                                bool enviarSms = itemConfig.EnviaSms;

                                if (itemConfig.EnviaWhatsApp)
                                {
                                    // Solo WhatsApp: el API guarda el messageId de Gupshup en onb_creacion y
                                    // el webhook sigue el estado. Con AMBOS el seguimiento sigue siendo el del SMS.
                                    bool soloWhatsApp = !itemConfig.EnviaSms;

                                    WriteLogFile($"Enviando WhatsApp ({itemConfig.Plantilla}): {item.obc_celular}");
                                    WhatsAppResultado resultWhatsApp = WhatsAppHelper.SendTemplate(new WhatsAppTemplateRequest
                                    {
                                        Tenant = tenantid,
                                        Destination = item.obc_celular,
                                        TemplateName = itemConfig.Plantilla,
                                        // El API toma los que pida la plantilla (ParamNames) y descarta el resto.
                                        Values = new Dictionary<string, string>
                                        {
                                            { "nombrecliente", NombreSaludo(item) },
                                            { "contacto", item.obc_contacto?.Trim() },
                                            { "razonsocial", item.obc_nombrecliente?.Trim() },
                                            { "urlformulario", linkurl },
                                            { "mensajeinicio", smsInit },
                                            { "mensajefin", smsFin }
                                        },
                                        CallbackData = numbermessagedata,
                                        Compania = soloWhatsApp ? item.obc_compania : null,
                                        CodigoCliente = soloWhatsApp ? item.obc_codigocliente : null
                                    });

                                    if (resultWhatsApp.Success)
                                    {
                                        WriteLogFile($"Resultado WhatsApp: {item.obc_celular} MessageId: {resultWhatsApp.MessageId}");

                                        // Si el API no alcanzo a marcar el registro, se marca aqui: con el estado
                                        // vacio el servicio lo volveria a tomar en el siguiente ciclo.
                                        if (soloWhatsApp && !string.IsNullOrWhiteSpace(resultWhatsApp.ErrorMessage))
                                        {
                                            WriteLogFile($"El API no actualizo el registro: {resultWhatsApp.ErrorMessage}");
                                            int resultUpdateWhatsApp = IbesHelper.UpdateState(tenantid, item.obc_compania, item.obc_codigocliente,
                                                resultWhatsApp.MessageId ?? numbermessagedata, "P");
                                            WriteLogFile("Resultado Registro IBES: " + resultUpdateWhatsApp);
                                        }
                                    }
                                    else
                                    {
                                        WriteLogFile($"WhatsApp no enviado a {item.obc_celular}: {resultWhatsApp.ErrorMessage}");
                                        if (soloWhatsApp)
                                        {
                                            WriteLogFile("Se envia por SMS para no dejar al cliente sin la invitacion.");
                                            enviarSms = true;
                                        }
                                    }
                                }

                                if (enviarSms)
                                {
                                    WriteLogFile("Enviando SMS:" + item.obc_celular);
                                    SMSRespuesta result = SMSHelper.SendSMS(fromSMS, item.obc_celular, urlEncode, numbermessagedata, tokenInfobip, linkurl);
                                    WriteLogFile("Resultado SMS:" + item.obc_celular + " MessageId: " + result.messages.FirstOrDefault().messageId);
                                    WriteLogFile("Actualizando Registro IBES");
                                    WriteLogFile($"tenantid: {tenantid}, obc_compania: {item.obc_compania}, obc_codigocliente: {item.obc_codigocliente}, messageId : {result.messages.FirstOrDefault().messageId}");
                                    // int resultUpdate = IbesHelper.UpdateState(tenantid, item.obc_compania, item.obc_codigocliente, result.messages.FirstOrDefault().messageId, result.messages.FirstOrDefault().status.groupName.Substring(0, 1));
                                    int resultUpdate = IbesHelper.UpdateState(tenantid, item.obc_compania, item.obc_codigocliente, result.messages.FirstOrDefault().messageId, "E");
                                    WriteLogFile("Resultado Registro IBES: " + resultUpdate);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        WriteLogFile($"Excepcion:: {ex.Message}");
                    }
                }

                if (flowInfobip == "true")
                {
                    try
                    {
                        lstResult = IbesHelper.GetList(tenantid).Take(1).ToList();
                        if (lstResult.Count > 0)
                        {
                            WriteLogFile($"Recorriendo Compañia: {itemCompania}");
                            WriteLogFile($"Procesando People");
                            WriteLogFile($"Inicio Tenant: {tenantid}");

                            foreach (var item in lstResult)
                            {

                                switch (item.obc_compania)
                                {
                                    case "RE":
                                        item.obc_celular = $"57{item.obc_celular}";
                                        datacountry = "Colombia";
                                        break;
                                    case "DD":
                                        item.obc_celular = $"51{item.obc_celular}";
                                        datacountry = "Peru";
                                        break;
                                    case "LA":
                                        item.obc_celular = $"593{item.obc_celular}";
                                        datacountry = "Ecuador";
                                        break;
                                    case "KR":
                                        item.obc_celular = $"1{item.obc_celular}";
                                        datacountry = "Estados Unidos";
                                        break;
                                    default:
                                        item.obc_celular = $"57{item.obc_celular}";
                                        datacountry = "Colombia";
                                        break;
                                }

                                string[] datatags = { "Signio" };
                                // string datatags = "Signio";
                                int datanumbermessage = RandomHelper.RandomNumber(1, 999999999);

                                WriteLogFile($"Numero de mensaje: {datanumbermessage}");

                                string numbermessagedata = tenantid + item.obc_codigocliente + datanumbermessage.ToString();
                                PeopleE people = new PeopleE();
                                {
                                    people.createdAt = DateTime.Today.ToString();
                                    people.modifiedAt = DateTime.Today.ToString();
                                    people.origin = "API";

                                    people.firstName = item.obc_contacto;
                                    people.lastName = item.obc_nombrecliente;
                                    people.externalId = item.obc_codigocliente;
                                    people.country = datacountry;
                                    people.tags = datatags;
                                    AtributesPeopleE customAttributes = new AtributesPeopleE();
                                    {
                                        customAttributes.digitalsignature = false;
                                        customAttributes.compania = item.obc_compania;
                                        customAttributes.codigocliente = item.obc_codigocliente;
                                        customAttributes.tipopersona = item.obc_tipopersona;
                                        customAttributes.tipoidentificacion = item.obc_tipoidentificacion;
                                        customAttributes.identificacion = item.obc_identificacion;
                                        customAttributes.nombrecliente = item.obc_nombrecliente;
                                        customAttributes.contacto = item.obc_contacto;
                                        customAttributes.region = item.obc_region;
                                        customAttributes.canal = item.obc_canal;
                                        customAttributes.emailgerente = item.obc_emailgerente;
                                        customAttributes.emailvendedor = item.obc_emailvendedor;
                                        customAttributes.emailcliente = item.obc_emailcliente;
                                        customAttributes.origen = item.obc_origen;
                                        customAttributes.celular = item.obc_celular;
                                        customAttributes.fechacreacion = item.obc_fechacreacion;
                                        customAttributes.tiposolicitud = item.obc_tiposolicitud;
                                        customAttributes.mensajeid = numbermessagedata;

                                    };
                                    people.customAttributes = customAttributes;


                                    InformationPeopleE informationPeopleE = new InformationPeopleE();
                                    List<phonePeopleE> phonePeopleE = new List<phonePeopleE>
                                        {
                                            new phonePeopleE
                                            {
                                                number = item.obc_celular
                                            }
                                        };


                                    List<emailPeopleE> emailPeopleE = new List<emailPeopleE>
                                        {
                                            new emailPeopleE
                                            {
                                                address = item.obc_emailcliente
                                            }
                                        };

                                    informationPeopleE.phone = phonePeopleE;
                                    informationPeopleE.email = emailPeopleE;

                                    people.contactInformation = informationPeopleE;

                                };


                                PeopleE lstResultPeople = null;
                                lstResultPeople = PeopleHelper.GetPeopleId(item.obc_celular, tokenInfobip);

                                if (lstResultPeople == null)
                                {
                                    int resultInsert = PeopleHelper.InsertPeople(people, tokenInfobip);
                                    WriteLogFile("Datos de Nuevo Registro (Cliente:" + people.customAttributes.nombrecliente + "/Identificación:" + people.customAttributes.identificacion + "/Correo:" + people.contactInformation.email[0].address + "/Teléfono:" + people.contactInformation.phone[0].number + "/Mensaje:" + people.customAttributes.mensajeid + ")");
                                    WriteLogFile("Resultado Nuevo Registro People INFOBIP: " + resultInsert.ToString());
                                }
                                else
                                {
                                    bool resultUpdate = PeopleHelper.UpdatePeopleID(people, item.obc_celular, tokenInfobip);
                                    WriteLogFile("Datos de Registro Actualizado (Cliente:" + people.customAttributes.nombrecliente + "/Identificación:" + people.customAttributes.identificacion + "/Correo:" + people.contactInformation.email[0].address + "/Teléfono:" + people.contactInformation.phone[0].number + "/Mensaje:" + people.customAttributes.mensajeid + ")");
                                    WriteLogFile("Resultado Actualización People INFOBIP: " + resultUpdate.ToString());
                                }

                                string textoParametros = "";
                                textoParametros = $"?obc_compania={item.obc_compania.Trim()}&obc_codigocliente={item.obc_codigocliente.Trim()}&obc_tipopersona={item.obc_tipopersona.Trim()}&obc_tipoidentificacion={item.obc_tipoidentificacion.Trim()}&obc_identificacion={item.obc_identificacion.Trim()}&obc_nombrecliente={item.obc_nombrecliente.Trim()}&obc_contacto={item.obc_contacto.Trim()}&obc_region={item.obc_region.Trim()}&obc_canal={item.obc_canal.Trim()}&obc_emailgerente={item.obc_emailgerente}&obc_emailvendedor={item.obc_emailvendedor.Trim()}&obc_emailcliente={item.obc_emailcliente.Trim()}&obc_origen={item.obc_origen.Trim()}&obc_celular={item.obc_celular.Trim()}&obc_tiposolicitud={item.obc_tiposolicitud.Trim()}&obc_messageId={numbermessagedata}";

                                string urlEncode = $"{smsInit}{Environment.NewLine}{companyUrlSignio}{tokenSignio}{textoParametros.Replace(" ", "%20")}{Environment.NewLine}{smsFin}";
                                WriteLogFile("Url Encode: " + urlEncode);

                                int resultUpdateState = IbesHelper.UpdateState(tenantid, item.obc_compania, item.obc_codigocliente, numbermessagedata, "E");
                                WriteLogFile("Resultado Registro IBES: " + resultUpdateState);

                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        WriteLogFile($"Excepcion:: {ex.Message}");
                    }
                }

            }


        }
        /// <summary>Nombre para el saludo de la plantilla: el contacto o, si no hay, el cliente.</summary>
        private static string NombreSaludo(OnbCreacionE item)
        {
            return string.IsNullOrWhiteSpace(item.obc_contacto) ? item.obc_nombrecliente?.Trim() : item.obc_contacto.Trim();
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
