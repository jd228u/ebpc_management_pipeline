using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.Models
{
    class AdditionalInfo
    {
        public AdditionalInfo (DateTime date, string category, string info)
        {
            Date = date;
            Category = category;
            Info = info;
        }

        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string Info { get; set; }
    }
}
