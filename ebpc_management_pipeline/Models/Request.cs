using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ebpc_management_pipeline.Models
{
    class Request
    {
        public Request(string requestID, string title, string description, DateTime submitDate, string priority, string status, string degreeRequirement, string searchCode, string requesterEmail)
        {
            RequestID = requestID;
            Title = title;
            Description = description;
            SubmitDate = submitDate;
            Priority = priority;
            Status = status;
            DegreeRequirement = degreeRequirement;
            SearchCode = searchCode;
            RequesterEmail = requesterEmail;
            Categories = new List<string>();
            Duration = DateTime.Now.Subtract(submitDate);
        }

        public string RequestID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime SubmitDate { get; set; }
        public string Priority { get; set; }//TODO: make enum
        public string Status { get; set; }//TODO: make enum
        public string DegreeRequirement { get; set; }
        public string SearchCode { get; set; }
        public string RequesterEmail { get; set; }
        public List<string> Categories { get; set; }
        public TimeSpan Duration { get; set; }

    }
}
