using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignioWS.Models
{
    public class ConfigCompanyE
    {
        public string tenant { get; set; }
        public string fromSMS { get; set; }
        public string urlSignio { get; set; }
        public string tokenSignio { get; set; }
        public string tokenInfobip { get; set; }
        public string mensajeInicio { get; set; }
        public string mensajeFin { get; set; }

        /// <summary>
        /// Canal de la invitacion (Data/ConfigCompanias.json del API):
        /// SMS (por defecto), WHATSAPP (si falla, se envia SMS) o AMBOS.
        /// </summary>
        public string canalEnvio { get; set; }

        /// <summary>Plantilla de WhatsApp configurada en el API. Por defecto onboarding_inicio.</summary>
        public string plantillaWhatsApp { get; set; }

        public string Canal => string.IsNullOrWhiteSpace(canalEnvio) ? "SMS" : canalEnvio.Trim().ToUpperInvariant();

        public bool EnviaWhatsApp => Canal == "WHATSAPP" || Canal == "AMBOS";

        /// <summary>Cualquier valor distinto de WHATSAPP incluye SMS (un valor mal escrito no deja sin envio).</summary>
        public bool EnviaSms => Canal != "WHATSAPP";

        public string Plantilla => string.IsNullOrWhiteSpace(plantillaWhatsApp) ? "onboarding_inicio" : plantillaWhatsApp.Trim();
    }
}
