using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class CategoryResponse : ViewModels.ViewModelBase
    {
        protected String category;
        public event EventHandler categoryClose;

        public CategoryResponse(String category)
        {
            this.category= category;
        }


        protected void OnCategoryClose()
        {
            categoryClose?.Invoke(this, new EventArgs());
        }
    }
}
