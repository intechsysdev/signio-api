using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Signio.Models
{
    public class SMSNotifications
    {
        public string notificationType { get; set; }
        public string recipient { get; set; }
        public string url { get; set; }
        public Int64 sendDateTime { get; set; }
        public string messageId { get; set; }
        public string callbackData { get; set; }
        public string bulkId { get; set; }

        public  RecipientInfo recipientInfo { get; set; }
        }

    public class RecipientInfo
        {
            public string deviceType { get; set; }
            public string os { get; set; }
            public string deviceName { get; set; }
        }
}
