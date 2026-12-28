using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignioWS.Models
{
    public class destinations {
        public string to { get; set; }
        public string messageId { get; set; }
    }

    public class tracking {
        public string baseurl {get; set;}
        public string processKey { get; set; }
        public string track { get; set; }
        public string type { get; set; }
    }

    public class messages
    {
        public string from { get; set; }
        public List<destinations> destinations { get; set; }
        public string text { get; set; }
        public bool flash { get; set; }
        public bool intermediateReport { get; set; }
        public string notifyUrl { get; set; }
        public string notifyContentType { get; set; }
        public string callbackData { get; set; }
        public int validityPeriod { get; set; }
        public string[] notifications { get; set; }

    }

    public class Response {
        public List<messages> messages {get;set;}
        public string bulkId { get; set; }
        public tracking tracking { get; set; }

    }
}
