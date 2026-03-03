using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.Models
{
    class EmailTemplate
    {
        public string Type { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }


        public EmailTemplate(String _type, String _subject, String _message)
        {
            Type = _type;
            Subject = _subject;
            Message = _message;
        }

    }
}
