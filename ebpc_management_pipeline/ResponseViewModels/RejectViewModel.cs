using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using ebpc_management_pipeline.Models;
using ebpc_management_pipeline.ViewModels;
using System.Data;


namespace ebpc_management_pipeline.ResponseViewModels
{
    class RejectViewModel : ResponsePage
    {
        private string selectedCategory;
        private string reason;
        private ObservableCollection<string> categories = new ObservableCollection<string>();

        public RejectViewModel(Request request) : base(request)
        {
            CategoriesView = CollectionViewSource.GetDefaultView(categories);
            GetCategories();
        }

        public ICommand RejectCommand => new UIHelpers.RelayCommand(Reject);

        public ICollectionView CategoriesView { get; private set; }


        // reason for rejecting 
        public string Reason
        {
            get { return reason; }
            set
            {
                reason = value.Trim();
                OnPropertyChanged("Reason");
            }
        }

        // get reason category
        private void GetCategories()
        {
            DataTable dt = new DataTable();
            dt = MySQL.selectQuery("select * from RejectionReason");

            foreach (DataRow row in dt.Rows)
            {
                categories.Add(row["reason"].ToString());
            }
        }

        private void Reject(object param)
        {
            RequestsDatabaseViewModel.Refresh();

            // get selected reason
            selectedCategory = (string)CategoriesView.CurrentItem;

            Console.WriteLine("Rejecting {0}. Reason: {1}", request.Title, selectedCategory);

            if (selectedCategory != null)
            { 
                //Add reject request to database
                MySQL.executeQuery("insert into RejectedRequest values('" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', '" + selectedCategory + "', '" + request.RequestID + "', '" + Reason + "')");
            }
            EmailSender.Rejection(request, selectedCategory);

            //Log activity
            new Activity(LoggedInUser.PermissionType, "reject", LoggedInUser.Email, request.RequestID, "");
            ActivityLogViewModel.Refresh();

            OnRequestClose();
        }
    }
}
