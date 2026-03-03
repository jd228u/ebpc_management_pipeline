using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using ebpc_management_pipeline.Models;
using ebpc_management_pipeline.ViewModels;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class AcceptViewModel : ResponsePage
    {     
        private ObservableCollection<ProjectManager> projectManagers = new ObservableCollection<ProjectManager>();
        private ProjectManager selectedProjectManager;

        public AcceptViewModel(Request request) : base(request)
        {
            ProjectManagersView = CollectionViewSource.GetDefaultView(projectManagers);
            ProjectManagersView.CurrentChanged += ProjectManagersView_CurrentChanged;

            GetProjectManagers();           
        }

        
        public ICollectionView ProjectManagersView { get; private set; }
        public ICollectionView Categories { get; private set; }

        public ICommand AcceptCommand => new UIHelpers.RelayCommand(Accept);        

        public ProjectManager SelectedProjectManager 
        {
            get { return selectedProjectManager; }
            set
            {
                selectedProjectManager = value;
                OnPropertyChanged("SelectedProjectManager");
            }
        }

        
        private void GetProjectManagers()
        {
            DataTable dt = new DataTable();
            dt = MySQL.selectQuery("select * from ProjectManager");

            foreach (DataRow row in dt.Rows)
            {
                projectManagers.Add(new ProjectManager(row["firstname"].ToString(), row["lastname"].ToString(), row["email"].ToString(), row["phoneNum"].ToString()));
            }
        }

        private void ProjectManagersView_CurrentChanged(object sender, EventArgs e)
        {
            if(ProjectManagersView.CurrentItem is ProjectManager)
            {
                SelectedProjectManager = (ProjectManager)ProjectManagersView.CurrentItem;
                Console.WriteLine("Selected project manager: {0} {1}", SelectedProjectManager.FirstName, SelectedProjectManager.LastName);
            }
        }

        private void Accept(object param)
        {
            Console.WriteLine("Accepting {0}", request.Title);

            //TODO: add accepting code
            RequestsDatabaseViewModel.Refresh();

            // Send an email to the requester to update the status of the request
            // and sends email to confirm assignment to the project manager
            //EmailSender.AcceptedAndAssigned(request, SelectedProjectManager);
            
            // Log activity
            if (SelectedProjectManager.Email != null)
            {
                new Activity(LoggedInUser.PermissionType, "accept", LoggedInUser.Email, request.RequestID, SelectedProjectManager.Email);
                MySQL.executeQuery(string.Format("insert into AcceptedRequest values ('{0}', '{1}', '{2}', '{3}')", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), request.RequestID, SelectedProjectManager.Email, LoggedInUser.Email));
            }
            ActivityLogViewModel.Refresh();

            OnRequestClose();            
        }
    }
}

