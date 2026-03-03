using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class ResponsePage : ViewModels.ViewModelBase
    {
        protected Models.Request request;
        public event EventHandler RequestClose;

        public ResponsePage(Models.Request request)
        {
            this.request = request;
        }


        protected void OnRequestClose()
        {
            RequestClose?.Invoke(this, new EventArgs());
        }
    }
}
