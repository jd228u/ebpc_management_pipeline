using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ViewModels
{
    class Page : ViewModelBase 
    {
        private bool isSelected = false;
        public string Title { get; set; }

        public bool IsSelected {
            get { return isSelected; }
            set
            {
                isSelected = value;
                OnPropertyChanged("IsSelected");
            }
        }
    }
}
