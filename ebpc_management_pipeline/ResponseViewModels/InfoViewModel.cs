using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using ebpc_management_pipeline.Models;
using ebpc_management_pipeline.ViewModels;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class InfoViewModel : ResponsePage
    {
        private ObservableCollection<string> categories = new ObservableCollection<string>();
        private ObservableCollection<AdditionalInfo> infos = new ObservableCollection<AdditionalInfo>();
        private string comments;
        private string selectedCategory;
        public InfoViewModel(Request request) : base(request)
        {
            LoadCategories(); 
            CategoriesView = CollectionViewSource.GetDefaultView(categories);
            CategoriesView.CurrentChanged += CategoriesView_CurrentChanged;
            
            LoadInfo();
            AdditionalInfoView = CollectionViewSource.GetDefaultView(infos);
        }

        public ICommand SubmitCommand => new UIHelpers.RelayCommand(Submit);

        public ICollectionView CategoriesView { get; private set; }

        public static ICollectionView AdditionalInfoView { get; private set; }

        public string Comments
        {
            get { return comments; }
            set { comments = value;
                OnPropertyChanged("Comments");
            }
        }

        private void LoadCategories()
        {
            DataTable dt = MySQL.selectQuery("Select infoCategory from AdditionalInfo");
            foreach (DataRow row in dt.Rows)
                categories.Add(row["infoCategory"].ToString());
        }

        private void LoadInfo()
        {
            infos.Clear();
            DataTable dt = MySQL.selectQuery("select date, infoCategory, infoProvided from MoreInfoRequired where requestID ='" + request.RequestID + "'");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string info = row["infoProvided"].ToString();
                    if (string.IsNullOrEmpty(info))
                        info = "";
                    infos.Add(new AdditionalInfo(DateTime.ParseExact(row["date"].ToString(), "d/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture), row["infoCategory"].ToString(), info));
                }
            }
        }

        public string SelectedCategory
        {
            get { return selectedCategory; }
            set
            {
                selectedCategory = value;
                OnPropertyChanged("SelectedCategory");
            }
        }

        private void CategoriesView_CurrentChanged(object sender, EventArgs e)
        {
            if (CategoriesView.CurrentItem is string)
            {
                SelectedCategory = (string)CategoriesView.CurrentItem;
            }
        }

        private void Submit(object param)
        {
            // send email to requester to notify them that they need to submit more information about their request
            EmailSender.AdditionalInfo(request, selectedCategory, comments);

            //Insert into database
            MySQL.executeQuery(string.Format("insert into MoreInfoRequired values ('{0}', '{1}', '{2}', '{3}', NULL, NULL)", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"), request.RequestID, selectedCategory, comments));


            // Log activity
            new Activity(LoggedInUser.PermissionType, "requestinfo", LoggedInUser.Email, request.RequestID, SelectedCategory);
            ActivityLogViewModel.Refresh();


            OnRequestClose();
        }
    }
}
