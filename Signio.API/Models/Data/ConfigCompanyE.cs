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
        /// Por donde envia el servicio Windows la invitacion: SMS (por defecto),
        /// WHATSAPP (si WhatsApp falla, cae a SMS) o AMBOS.
        /// </summary>
        public string CanalEnvio { get; set; }

        /// <summary>Plantilla de WhatsApp (Name en Data/WhatsappTemplates.json). Por defecto onboarding_inicio.</summary>
        public string PlantillaWhatsApp { get; set; }
    }
}
