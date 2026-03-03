using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ebpc_management_pipeline.Models;

namespace ebpc_management_pipeline.ResponseViewModels
{
    public enum ResponseOption { Accept, Reject, Info, Note }
    class ResponseViewModel : ResponsePage
    {
        public ResponseViewModel(ResponseOption option, Request request) : base(request)
        {
            switch (option) {
                case ResponseOption.Accept:
                    Page = new AcceptViewModel(request);
                    break;
                case ResponseOption.Reject:
                    Page = new RejectViewModel(request);
                    break;
                case ResponseOption.Info:
                    Page = new InfoViewModel(request);
                    break;
                case ResponseOption.Note:
                    Page = new AddNoteViewModel(request);
                    break;
                default:
                    Console.WriteLine("No page to display yet");
                    break;       
            }

            Request = request;
            if(Page != null) Page.RequestClose += (s, e) => OnRequestClose();
        }

        public ResponsePage Page { get; private set; }

        public Request Request { get; private set; }


    }
}
