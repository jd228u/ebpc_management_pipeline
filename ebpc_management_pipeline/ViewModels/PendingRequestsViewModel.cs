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

namespace ebpc_management_pipeline.ViewModels
{
    class PendingRequestsViewModel : Page
    {
        private bool reqSorted = false; // default false
        private string selectedFilterOption;
        public PendingRequestsViewModel()
        {
            Title = "Pending Requests";
            RequestsView = CollectionViewSource.GetDefaultView(Requests);
            Refresh();
        }

        public ICollectionView RequestsView { get; private set; }
        public ObservableCollection<Request> Requests { get; set; } = new ObservableCollection<Request>();

        public ICommand AcceptCommand => new UIHelpers.RelayCommand(Accept);
        public ICommand RejectCommand => new UIHelpers.RelayCommand(Reject);
        public ICommand MoreInfoCommand => new UIHelpers.RelayCommand(MoreInfo);
        public ICommand AddNoteCommand => new UIHelpers.RelayCommand(AddNote);
        public ICommand RefreshCommand => new UIHelpers.RelayCommand(Refresh);
        public ICommand SortCommand => new UIHelpers.RelayCommand(Sort);

        // Public list of FilterOptions
        public List<String> FilterOptions { get; set; } = new List<String>()
        {
            "All",
            "Critical",
            "High",
            "Medium",
            "Low"
        };
        // This is the selected filter option
        public string SelectedFilterOption
        {
            get { return selectedFilterOption; }
            set
            {
                selectedFilterOption = value;
                OnPropertyChanged("SelectedFilterOption");
                Console.WriteLine("SelectedFilterOption changed to: " + SelectedFilterOption);
                FilterRequestView();
            }
        }

        // Method to update the Request View to match the selected filter
        // Supports "All", "Critical", "High", "Medium" & "Low"
        private void FilterRequestView()
        {
            // restore all pending requests to the view
            Refresh();
            if (selectedFilterOption == "All")
            {
                // return the refreshed view
                return;
            }
            // else do some list manipulation
            
            // get all of the requests in the Requests list
            var requests = Requests.ToList();
            var sortedRequests = new List<Request>(); // list of sorted items
            if (selectedFilterOption == "Critical")
            {
                foreach (var request in requests)
                {
                    if (request.Priority == "critical")
                    {
                        sortedRequests.Add(request);
                    }
                }
            }
            else if (selectedFilterOption == "High")
            {
                foreach (var request in requests)
                {
                    if (request.Priority == "high")
                    {
                        sortedRequests.Add(request);
                    }
                }
            }
            else if (selectedFilterOption == "Medium")
            {
                foreach (var request in requests)
                {
                    if (request.Priority == "medium")
                    {
                        sortedRequests.Add(request);
                    }
                }
            }
            else if (selectedFilterOption == "Low")
            {
                foreach (var request in requests)
                {
                    if (request.Priority == "low")
                    {
                        sortedRequests.Add(request);
                    }
                }
            }
            Requests.Clear();
            foreach (var request in sortedRequests)
            {
                Requests.Add(request);
            }
            RequestsView.Refresh();
        }

        // Sort the requests by priority
        // If the requests aren't sorted, sort crit>med>high>low
        // Else, sort low>med>high>crit
        private void Sort(object param)
        {
            // get all of the requests in the Requests list
            var requests = Requests.ToList();
            var sortedRequests = new List<Request>(); // list of sorted items

            // if the requests aren't sorted, sort them
            if (!reqSorted)
                {
                // tried to create custom sorts / comparers but couldn't get it to work
                // low kept getting sorted above medium >:(
                // so I just did it the old fashioned way pls forgive
                foreach (var request in requests)
                {
                    if (request.Priority == "critical")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "high")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "medium")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "low")
                    {
                        sortedRequests.Add(request);
                    }
                }
                // clear the Requests list
                Requests.Clear();
                // add the sorted requests to the Requests
                foreach (var request in sortedRequests)
                {
                    Requests.Add(request);
                }
                reqSorted = true;
            }
            else
            {
                // reverse the sort manually
                foreach (var request in requests)
                {
                    if (request.Priority == "low")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "medium")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "high")
                    {
                        sortedRequests.Add(request);
                    }
                }
                foreach (var request in requests)
                {
                    if (request.Priority == "critical")
                    {
                        sortedRequests.Add(request);
                    }
                }
                Requests.Clear();
                foreach (var request in sortedRequests)
                {
                    Requests.Add(request);
                }
                reqSorted = false;
            }
            RequestsView.Refresh();
        }

        private void Refresh(object param = null)
        {
            Requests.Clear();
            foreach(Request req in RequestDatabaseController.GetRequests())
                if (req.Status == "pending")
                    Requests.Add(req);
        }

        private void Accept(object param)
        {
            Console.WriteLine("You selected the accept button");
            LoadResponse(ResponseViewModels.ResponseOption.Accept);
        }
        private void Reject(object param)
        {
            Console.WriteLine("You selected the reject button");
            LoadResponse(ResponseViewModels.ResponseOption.Reject);
        }
        private void MoreInfo(object param)
        {
            Console.WriteLine("You selected the more info button");
            LoadResponse(ResponseViewModels.ResponseOption.Info);
        }
        private void AddNote(object param)
        {
            Console.WriteLine("You selected the add note button");
            LoadResponse(ResponseViewModels.ResponseOption.Note);
        }

        private void LoadResponse(ResponseViewModels.ResponseOption option) {
            ResponseViewModels.ResponseViewModel vm = new ResponseViewModels.ResponseViewModel(option, (Request)RequestsView.CurrentItem);            
            ResponseWindow window = new ResponseWindow() { DataContext = vm };
            vm.RequestClose += (s, e) => window.Close();
            window.ShowDialog();
            Refresh();
            //RequestsDatabaseViewModel.LoadData();
        }
    }
}
