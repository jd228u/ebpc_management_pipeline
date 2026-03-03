using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class ManagerResponse : ViewModels.ViewModelBase
    {
        protected Models.ProjectManager manager;
        public event EventHandler managerClose;

        public ManagerResponse(Models.ProjectManager manager)
        {
            this.manager = manager;
        }


        protected void OnManagerClose()
        {
            managerClose?.Invoke(this, new EventArgs());
        }
    }
}
