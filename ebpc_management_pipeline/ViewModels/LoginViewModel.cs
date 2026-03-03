using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Data;
using ebpc_management_pipeline.Models;
using System.Windows;
using System.Security;
using System.Windows.Controls;

namespace ebpc_management_pipeline.ViewModels
{    
    public static class LoggedInUser
    { 
        public static string Email { get; set; } 
        public static string PermissionType { get; set; }
    }
    class LoginViewModel : Page
    {
        private string message;
        private string searchString;
        private Request searchedRequest;
        bool statusVisibility;
        
        //this class breaks mvvm a lot. Fix if have time.
        public LoginViewModel()
        {
            Title = "Login";
            StatusVisibility = false;
            message = string.Empty;
        }

        public ICommand SubmitCommand =>new UIHelpers.RelayCommand(Submit);
        public ICommand SearchCommand =>new UIHelpers.RelayCommand(Search);
        public ICommand LoginCommand =>new UIHelpers.RelayCommand(Login);
        public ICommand EditCommand => new UIHelpers.RelayCommand(Edit);
        public ICommand CancelCommand => new UIHelpers.RelayCommand(Cancel);
        public ICommand MoreInfoCommand => new UIHelpers.RelayCommand(MoreInfo);
        public ICommand HelpCommand => new UIHelpers.RelayCommand(Help);

        // returns the searched request
        public Request SearchedRequest
        {
            get { return searchedRequest; }
            set
            {
                searchedRequest = value;
                StatusVisibility = searchedRequest != null;
                OnPropertyChanged("SearchedRequest");
            }
        }

        // activates the visibility of the statusVisibility
        
        public bool StatusVisibility
        {
            get { return statusVisibility; }
            set
            {
                statusVisibility = value;
                OnPropertyChanged("StatusVisibility");
            }
        }

        public string Email { get; set; }
        public SecureString SecurePassword {  private get; set;  }

        public string Message
        {
            get { return message; }
            set
            {
                message = value;
                OnPropertyChanged("Message");
            }
        }

        // gets the search code input
        public string SearchString
        {
            get { return searchString; }
            set
            {
                searchString = value.Trim();
                OnPropertyChanged();
            }
        }

        // method invoked when the user clicks the button to add more info
        // aka respond to request for more information
        private void MoreInfo(object param)
        {
            Console.WriteLine("More info was clicked!");
            // create a new window for the user to submit more info
            var window = new MoreInfoWindow
            {
                DataContext = new MoreInfoViewModel(SearchedRequest)
            };
            window.ShowDialog();
        }

        // method invoked when the user clicks the 'need help' button for password assistance
        private void Help(object param)
        {
            Console.WriteLine("Need Help? was clicked!");
            NeedHelpWindow window = new NeedHelpWindow();
            NeedHelpViewModel vm = new NeedHelpViewModel(window);
            window.DataContext = vm;
            window.ShowDialog();
        }

        // method invoked when the user clicks the button to edit a request
        private void Edit(object param)
        {
            // create the edit window
            EditWindow window = new EditWindow();
            // create the edit view model
            EditViewModel vm = new EditViewModel(window, searchedRequest);
            // set the edit window's data context to the edit view model
            window.DataContext = vm;
            // show the edit window
            window.ShowDialog();
        }

        // method invoked when the user cancels their request
        private void Cancel(object param)
        {
            // ask the user if they are sure they want to cancel
            MessageBoxResult result = MessageBox.Show("Are you sure you want to cancel this request?", "Cancel Request", MessageBoxButton.YesNo, MessageBoxImage.Question);
            // if the user is sure they want to cancel
            if (result == MessageBoxResult.Yes)
            {
                // display a message to the user that the request has been cancelled
                MessageBox.Show("Request has been cancelled.", "Request Cancelled", MessageBoxButton.OK, MessageBoxImage.Information);
                
                // ******************* TODO send an email to the user confirming the cancellation

                // get the requestID associated with the searchstring
                string searchedRequestID = "SELECT requestID FROM Request WHERE searchcode = '" + SearchString + "'";
                // get the requestID from the database
                DataTable dt = MySQL.selectQuery(searchedRequestID);
                // get the requestID from the datatable
                string requestID = dt.Rows[0]["requestID"].ToString();
                Console.WriteLine("REQID QUERRY: " + requestID);

                // delete each row from the RequestHasCategory table where requestID == this request id
                string deleteRequestHasCategoryQuery = "DELETE FROM RequestHasCategory WHERE requestID = '" + requestID + "'";
                Console.WriteLine("DEL HASCAT QUERRY: " + deleteRequestHasCategoryQuery);
                MySQL.executeQuery(deleteRequestHasCategoryQuery);

                // delete the request from the request table where searchcode = searchcode
                string deleteRequestQuery = "DELETE FROM Request WHERE searchcode = '" + SearchString + "'";
                Console.WriteLine("DEL REQ QUERRY: " + deleteRequestQuery);
                // execute the query
                MySQL.executeQuery(deleteRequestQuery);

                // TODO update the view or does it update?
            }

        }

        private void Submit(object param)
        {
            // create the request window
            RequestWindow window = new RequestWindow();
            // create the request view model
            RequestViewModel vm = new RequestViewModel(window);
            // set the request window's data context to the request view model
            window.DataContext = vm;
            // show the request window
            window.ShowDialog();
        }

        // this method is invoked when the user presses the "Go" button to search for a request
        private void Search(object param)
        {  
            SearchedRequest = RequestDatabaseController.GetSearchedRequest(SearchString);
            Message = SearchedRequest == null ? string.Format("Could not find a request with search code '{0}'", SearchString) : "";
        }

        private void Login(object param)
        {
            DataTable dt = MySQL.selectQuery("select * from User");
            if (dt == null)
            {
                LoginFailed("Please check you are connected to the internet.");
                return;
            }

            var rows = dt.Select(string.Format("email = '{0}'", Email));
            if (rows.Length == 1)
            {
                //TODO: make more secure, i.e. store hash and not having string in memory
                var p1 = rows[0]["password"].ToString();
                //this obviously defeats purpose of securestring, but it is temporary given how passwords are currently stored in database.
                var p2 = new System.Net.NetworkCredential(string.Empty, SecurePassword).Password;
                if (p1 == p2)
                {
                    LoggedInUser.Email = rows[0]["email"].ToString();
                    LoggedInUser.PermissionType = rows[0]["permissionType"].ToString();
                    OpenMainApplication(new Models.User(

                         rows[0]["email"].ToString(),
                         rows[0]["firstname"].ToString(),
                         rows[0]["lastname"].ToString(),
                         rows[0]["password"].ToString(),
                         rows[0]["permissionType"].ToString()
                    ));

                }
                else LoginFailed("Invalid password. Please try again.");
            }
            else LoginFailed("Invalid email address. Please try again.");
        }

        private void LoginFailed(string message)
        {
            MessageBox.Show(message, "Login failed", MessageBoxButton.OK);
        }

        private void OpenMainApplication(User user)
        {
            MainWindow window = new MainWindow();
            HomePageViewModel vm = new HomePageViewModel(user);
            window.DataContext = vm;
            window.ShowDialog();
        }
    }
}