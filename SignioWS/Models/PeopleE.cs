using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignioWS.Models
{
    public class PeopleE
    {

        public string createdAt { get; set; }
        public string modifiedAt { get; set; }
        public int id { get; set; }
        public string type { get; set; }
        public string origin { get; set; }
        public string modifiedFrom { get; set;}
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string externalId { get; set; }
        public string country { get; set; }
        public string[] tags { get; set; }

        public AtributesPeopleE customAttributes  { get; set; }
        public InformationPeopleE contactInformation { get; set; }

    }
    public class AtributesPeopleE
    {
        public bool digitalsignature { get; set; }
        public string compania { get; set; }
        public string codigocliente { get; set; }
        public string tipopersona { get; set; }
        public string tipoidentificacion { get; set; }
        public string identificacion { get; set; }
        public string nombrecliente { get; set; }
        public string contacto { get; set; }
        public string region { get; set; }
        public string canal { get; set; }
        public string emailgerente { get; set; }
        public string emailvendedor { get; set; }
        public string emailcliente { get; set; }
        public string origen { get; set; }
        public string celular { get; set; }
        public string fechacreacion { get; set; }
        public string tiposolicitud { get; set; }
        public string mensajeid { get; set; }


    }
    public class InformationPeopleE
    {
        public List<phonePeopleE> phone { get; set; }
        public List<emailPeopleE> email { get; set; }
    }

    public class phonePeopleE
    {
        public string number { get; set; }
    }

    public class emailPeopleE
    {
        public string address { get; set; }
    }

    public class errorPeopleE
    {
        public string errorCode { get; set; }
        public string errorMessage { get; set; }

    }


}
