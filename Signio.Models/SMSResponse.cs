using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Signio.Models
{
    public class Results
    {
        public List<result> results { get; set; }

    }
    public class result
    {
        public string bulkId { get; set; }
        public string messageId { get; set; }
        public string to { get; set; }
        public string sentAt { get; set; }
        public string doneAt { get; set; }
        public int smsCount { get; set; }
        public Price price { get; set; }
        public Status status { get; set; }
        public Error error { get; set; }
        public string callbackData { get; set; }
    }

    public class Price
    {
        public decimal pricePerMessage { get; set; }
        public string currency { get; set; }
    }

    public class Status
    {
        public int groupId { get; set; }
        public string groupName { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
    }

    public class Error
    {
        public int groupId { get; set; }
        public string groupName { get; set; }
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public bool permanent { get; set; }
    }

}
