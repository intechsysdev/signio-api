using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signio.API.Models.Data
{
    public class ConfigCompanyE
    {
        public string Tenant { get; set; }
        public string FromSMS { get; set; }
        public string URLSignio { get; set; }
        public string TokenSignio { get; set; }
        public string TokenInfobip { get; set; }
        public string MensajeInicio { get; set; }
        public string MensajeFin { get; set; }

        /// <summary>
        /// Por donde envía el servicio la invitación: SMS (por defecto),
        /// WHATSAPP (si WhatsApp falla, cae a SMS) o AMBOS.
        /// </summary>
        public string CanalEnvio { get; set; }

        /// <summary>Plantilla de WhatsApp (campo Name). Por defecto onboarding_inicio.</summary>
        public string PlantillaWhatsApp { get; set; }
    }
}
