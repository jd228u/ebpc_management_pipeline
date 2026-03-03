using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using ebpc_management_pipeline.Models;

namespace ebpc_management_pipeline.ViewModels
{
    class RequestsDatabaseViewModel : Page
    {
        private bool reqSorted = false; // default false
        private string selectedFilterOption;
        private string selectedStatusFilter;
        private string selectedCategory;
        private Request selectedRequest;
        private RequestDetailsWindow window = null;

        private ObservableCollection<string> categories = new ObservableCollection<string>();
        private static ObservableCollection<string> reqIDs = new ObservableCollection<string>();
        private static ObservableCollection<Request> requests = new ObservableCollection<Request>();


        public RequestsDatabaseViewModel()
        {
            Title = "Requests database";

            RequestsView = CollectionViewSource.GetDefaultView(requests);
            CategoriesView = CollectionViewSource.GetDefaultView(categories);
            LoadData();
            RefreshFilters();
        }
        
        public ICollectionView RequestsView { get; private set; }
        public ICollectionView CategoriesView { get; private set; }
        public ICommand SortCommand => new UIHelpers.RelayCommand(Sort);
        public ICommand SelectCommand => new UIHelpers.RelayCommand(ShowRequest);

        public Request SelectedRequest
        {
            get { return selectedRequest; }
            set
            {
                selectedRequest = value;
                OnPropertyChanged("SelectedRequest");
            }
        }

        private void ShowRequest(object param)
        {
            // create the edit window
            window = new RequestDetailsWindow();
            // create the edit view model
            RequestDetailsViewModel vm = new RequestDetailsViewModel(window, SelectedRequest);
            // set the edit window's data context to the edit view model
            window.DataContext = vm;
            // show the edit window
            window.ShowDialog();
        }

        // Sort the requests by priority
        private void Sort(object param)
        {
            List<Request> sorted = null;
            if (!reqSorted)
            {
                sorted = requests
                    .OrderBy(i => i.Priority == "low")
                    .ThenBy(i => i.Priority == "medium")
                    .ThenBy(i => i.Priority == "high")
                    .ThenBy(i => i.Priority == "critical")
                    .ToList();

                reqSorted = true;
            }
            else
            {
                sorted = requests
                    .OrderBy(i => i.Priority == "critical")
                    .ThenBy(i => i.Priority == "high")
                    .ThenBy(i => i.Priority == "medium")
                    .ThenBy(i => i.Priority == "low")
                    .ToList();

                reqSorted = false;
            }

            requests.Clear();
            foreach (Request r in sorted)
                requests.Add(r);

            RequestsView.Refresh();
        }

        // Public list of FilterOptions
        public List<string> FilterOptions { get; set; } = new List<string>()
        {
            "All",
            "Critical",
            "High",
            "Medium",
            "Low",
        };

        // This is the selected filter option
        public string SelectedFilterOption
        {
            get { return selectedFilterOption; }
            set
            {
                selectedFilterOption = value.ToLower();
                OnPropertyChanged("SelectedFilterOption");
                FilterRequestView();
            }
        }
        public List<string> StatusFilter { get; set; } = new List<string>()
        {
            "All",
            "Pending",
            "Accepted",
            "Rejected"
        };

        public string SelectedStatusFilter
        {
            get { return selectedStatusFilter; }
            set
            {
                selectedStatusFilter = value.ToLower();
                OnPropertyChanged("SelectedStatusFilter");
                StatusFilterView();
            }
        }
        public string SelectedCategory
        {
            get { return selectedCategory; }
            set
            {
                selectedCategory = value;
                OnPropertyChanged("SelectedCategory");
                CategoryFilterView();
            }
        }

        private string Filter(string type, string option)
        {
            string query = "";
            if (type != "category")
                query = "select * from Request r where " + type + " = '" + option + "'";
            else
                query = "select r.* from Request r inner join RequestHasCategory c on r.requestID = c.requestID where c.categoryName = '" + option + "'";

            if (type != "status")
            {
                if (!string.IsNullOrEmpty(SelectedStatusFilter) && SelectedStatusFilter != "all")
                    query += " and r.status = '" + SelectedStatusFilter + "'";
            }
            if (type != "priority")
            {
                if (!string.IsNullOrEmpty(SelectedFilterOption) && SelectedFilterOption != "all")
                    query += " and r.priority = '" + SelectedFilterOption + "'";
            }
            if (type != "category")
            {
                if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All")
                {
                    query = "select r.* from Request r inner join RequestHasCategory c on r.requestID = c.requestID where r." + type + " = '" + option + "' and c.categoryName = '" + SelectedCategory + "'";
                    if (type != "status")
                    {
                        if (!string.IsNullOrEmpty(SelectedStatusFilter) && SelectedStatusFilter != "all")
                            query += " and r.status = '" + SelectedStatusFilter + "'";
                    }
                    if (type != "priority")
                    {
                        if (!string.IsNullOrEmpty(SelectedFilterOption) && SelectedFilterOption != "all")
                            query += " and r.priority = '" + SelectedFilterOption + "'";
                    }
                }
            }

            return query;
        }

        private void FilterRequestView()
        {
            requests.Clear();
            if (SelectedFilterOption != "all")
            {
                DataTable dt = MySQL.selectQuery(Filter("priority", SelectedFilterOption));
                foreach (DataRow row in dt.Rows)
                    requests.Add(RequestDatabaseController.GetRequestFromRow(row));                
            }
            else
            {
                if (!string.IsNullOrEmpty(SelectedStatusFilter) && SelectedStatusFilter != "all")
                {
                    DataTable dt = MySQL.selectQuery(Filter("status", SelectedStatusFilter));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                } 
                else if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All")
                {
                    DataTable dt = MySQL.selectQuery(Filter("category", SelectedCategory));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                }
                else
                {
                    Refresh();
                }
            }
            RequestsView.Refresh();
        }
        
        private void StatusFilterView()
        {
            requests.Clear();
            if (SelectedStatusFilter != "all")
            {
                DataTable dt = MySQL.selectQuery(Filter("status", SelectedStatusFilter));
                foreach (DataRow row in dt.Rows)
                    requests.Add(RequestDatabaseController.GetRequestFromRow(row));
            }
            else
            {
                if (!string.IsNullOrEmpty(SelectedFilterOption) && SelectedFilterOption != "all")
                {
                    DataTable dt = MySQL.selectQuery(Filter("priority", SelectedFilterOption));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                }
                else if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All")
                {
                    DataTable dt = MySQL.selectQuery(Filter("category", SelectedCategory));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                }
                else
                {
                    Refresh();
                }
            }
            RequestsView.Refresh();
        }

        public string SearchString { get; set; }

        public ICommand SearchCommand => new UIHelpers.RelayCommand(Search);
        private void RefreshFilters()
        {
            // get categories for drop down button
            DataTable dt = new DataTable();
            dt = MySQL.selectQuery("select * from Category");

            categories.Add("All");
            foreach (DataRow row in dt.Rows)
            {
                categories.Add(row["categoryName"].ToString());
            }
        }

        // get requestID of requests with categories that match selected category
        private void CategoryFilterView()
        {
            requests.Clear();
            if (selectedCategory != "All")
            {
                DataTable dt = MySQL.selectQuery(Filter("category", SelectedCategory));
                foreach (DataRow row in dt.Rows)
                    requests.Add(RequestDatabaseController.GetRequestFromRow(row));
            }
            else
            {
                if (!string.IsNullOrEmpty(SelectedFilterOption) && SelectedFilterOption != "all")
                {
                    DataTable dt = MySQL.selectQuery(Filter("priority", SelectedFilterOption));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                }
                else if (!string.IsNullOrEmpty(SelectedStatusFilter) && SelectedStatusFilter != "all")
                {
                    DataTable dt = MySQL.selectQuery(Filter("status", SelectedStatusFilter));
                    foreach (DataRow row in dt.Rows)
                        requests.Add(RequestDatabaseController.GetRequestFromRow(row));
                }
                else
                {
                    Refresh();
                }
            }
            RequestsView.Refresh();
        }

        private static void LoadData()
        {
            foreach (Request req in RequestDatabaseController.GetRequests())
                requests.Add(req);
        }

        public static void Refresh()
        {
            requests.Clear();
            reqIDs.Clear();
            LoadData();
        }

        private void Search(object param)
        {
            if (SearchString != null)
            {
                RequestsView.Filter = new Predicate<object>(searchFilter);

                //Log activity
                new Activity(LoggedInUser.PermissionType, "search", LoggedInUser.Email, SearchString, "Requests database");
                ActivityLogViewModel.Refresh();
            }
            return;
        }
        private bool searchFilter(object item)
        {
            Request request = item as Request;

            if (request.RequestID.Contains(SearchString) || request.Title.Contains(SearchString) || request.SearchCode.Contains(SearchString) || request.RequesterEmail.Contains(SearchString) || request.Description.Contains(SearchString))
                return true;
            return false;
        }
    }
}
