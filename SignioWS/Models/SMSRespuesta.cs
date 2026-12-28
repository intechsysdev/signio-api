using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignioWS.Models
{
    public class status
    {
        public int groupId { get; set; }
        public string groupName { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }

    }
    public class messageRespuesta
    {
        public string to { get; set; }
        public status status { get; set; }
        public string messageId { get; set; }

    }
    public class SMSRespuesta
    {
        public string bulkId { get; set; }
        public List<messageRespuesta> messages { get; set; }
    }
}
