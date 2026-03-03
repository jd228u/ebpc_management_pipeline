using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class TemplateResponse : ViewModels.ViewModelBase
    {
        protected Models.EmailTemplate template;
        public event EventHandler templateClose;

        public TemplateResponse(Models.EmailTemplate template)
        {
            this.template = template;
        }


        protected void OnTemplateClose()
        {
            templateClose?.Invoke(this, new EventArgs());
        }
    }
}
