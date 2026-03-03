using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ebpc_management_pipeline.Models;

namespace ebpc_management_pipeline.ViewModels
{
    class HomePageViewModel : ViewModelBase
    {
        private Dictionary<PageName, Page> pages;
        private Page selectedPage;
        private User user;

        public HomePageViewModel(User user)
        {
            InitialisePages();
            User = user;
        }

        public Page SelectedPage { 
            get { return selectedPage; }
            set {
                selectedPage = value;
                OnPropertyChanged("SelectedPage");
            }        
        }
        
        public User User {
            get { return user; }
            private set { user = value;
                OnPropertyChanged("User");
            }        
        } 

        public ICommand SelectPageCommand => new UIHelpers.RelayCommand(SelectPage);

        private void InitialisePages()
        {
            pages = new Dictionary<PageName, Page>() {
                { PageName.PendingRequests, new PendingRequestsViewModel() },
                { PageName.RequestsDatabase, new RequestsDatabaseViewModel() },
                { PageName.StatsReport, new StatisticsReportsViewModel()},
                { PageName.ActivityLog, new ActivityLogViewModel() },
                { PageName.Admin, new AdminViewModel() }
            };
            SelectPage(pages.First().Key);
        }

        private void SelectPage(object param)
        {
            if(param is PageName name && pages.TryGetValue(name, out Page selected))
            {
                if (SelectedPage != null)
                    SelectedPage.IsSelected = false;
                SelectedPage = selected;
                SelectedPage.IsSelected = true;
            }                
        }        
    }
}
