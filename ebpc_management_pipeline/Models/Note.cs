using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.Models
{
    class Note
    {
        public Note (string id, string subject, string body, string date, string requestID, string user)
        {
            ID = id;
            Subject = subject;
            Body = body;
            Date = DateTime.ParseExact(date, "d/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture);
            RequestID = requestID;
            User = user;
        }

        public string ID { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime Date { get; set; }
        public string RequestID { get; set; }
        public string User { get; set; }
    }
}
