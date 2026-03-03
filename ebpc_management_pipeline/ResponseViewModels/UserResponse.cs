using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class UserResponse : ViewModels.ViewModelBase
    {
        public Models.User user;
        public event EventHandler userClose;

        public UserResponse(Models.User user)
        {
            this.user = user;
        }


        protected void OnUserClose()
        {
            userClose?.Invoke(this, new EventArgs());
        }
    }
}

