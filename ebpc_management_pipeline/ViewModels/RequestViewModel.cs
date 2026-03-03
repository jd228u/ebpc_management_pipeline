using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using static ebpc_management_pipeline.RequestWindow;
using ebpc_management_pipeline.Models;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;

namespace ebpc_management_pipeline.ViewModels
{
    class RequestViewModel : Page
    {
        private string reqTitle;
        private string reqStatement;
        private string reqFName;
        private string reqLName;

        private string reqEmail;
        private string reqContact;
        private bool isTertiaryReq;
        private string reqPriority;
        private ObservableCollection<ReqTypes> requestTypes;
        private List<string> requestTypesChecked;
        private RequestWindow window;  // reference to the current window

        public RequestViewModel()
        {
            Title = "Request Form";
            reqPriority = "Low"; // set default value
        }

        public RequestViewModel(RequestWindow window)
        {
            this.window = window;
        }

        public ICommand SubmitCommand => new UIHelpers.RelayCommand(Submit);
        public ICommand PriorityCommand => new UIHelpers.RelayCommand(Priority);

        // This method is called when the user selects a priority
        private void Priority(object param)
        {
            reqPriority = param.ToString();
            //Console.WriteLine("Priority:" + param.ToString());     
        }

        // This method is called when the user's clicks the Submit button.
        private void Submit(object param)
        {
            requestTypesChecked = new List<string>(); // init type list

            // get checked request types
            foreach (var item in RequestTypes)
            {
                if (item.IsChecked)
                {
                    requestTypesChecked.Add(item.Type); // add the type to the list
                    // test output
                    Console.WriteLine("You checked: " + item.Type);
                }
            }

            // Validate the form
            if (ValidateForm())
            {
                Console.WriteLine("Form PASSED");

                if (IsValidEmail(reqEmail))
                {
                    Console.WriteLine("Email PASSED");
                    
                    // if the requester email doesn't exist
                    if (!MySQL.EmailExists(reqEmail))
                    {
                        Console.WriteLine("Adding new requester to the db for email= " + reqEmail);

                        // inserts new requester into the database
                        string query = "insert into Requester values ('" + reqEmail + "', '" + reqFName + "', '" + reqLName + "', '" + reqContact + "')";
                        MySQL.executeQuery(query);
                    }
                    else
                    {
                        Console.WriteLine(reqEmail + " already exists in the database");
                    }

                    // formats date of request
                    DateTime myDateTime = DateTime.Now;
                    string sqlFormattedDate = myDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");

                    // generates new request ID
                    DataTable dt = new DataTable();
                    dt = MySQL.selectQuery("select requestID from Request ORDER BY lpad(requestID, (select max(length(requestID)) from Request), '0') DESC LIMIT 1");
                    string requestID = "RQ-" + (int.Parse(dt.Rows[0][0].ToString().Substring(3)) + 1);

                    // convert bool degRequirement to 0 or 1
                    int degRequirement = isTertiaryReq ? 1 : 0;

                    // generate random search code
                    string searchCode = SearchCodeGenerator();

                    // (Create new request) - inserting new row into Request table
                    string newRequestString = "insert into Request values ('" + requestID + "', '" + reqTitle + "', '" + reqStatement + "', '" + sqlFormattedDate + "', '" + reqPriority + "'," +
                    " 'Pending', '" + degRequirement + "', '" + searchCode + "', '" + reqEmail + "');";

                    MySQL.executeQuery(newRequestString);

                    // insert categories requestTypesChecked

                    foreach (String c in requestTypesChecked)
                    {
                        string query = "insert into RequestHasCategory values ('" + requestID + "', '" + c + "')";
                        MySQL.executeQuery(query);
                    }

                    // Log activity
                    new Activity("Requester", "submit", reqEmail, requestID, "");
                    ActivityLogViewModel.Refresh();

                    MessageBox.Show("Your request has been submitted, confirmation will be sent to " + reqEmail , "Request Submitted", MessageBoxButton.OK, MessageBoxImage.Information);
                    EmailSender.SendRequestSubmitEmail(reqEmail, reqFName, reqTitle, searchCode);
                    // close the window
                    window.Close();
                }
                else
                {
                    Console.WriteLine(reqEmail + " ! triggered bad email format");
                    MessageBox.Show("Please check your email format");
                }        
                return;                            
            }
            else
                // invalid
            {
                Console.WriteLine("ValidateForm FAILED");
                return;
            }
        }

        // This method generates a search code for a request
        private string SearchCodeGenerator()
        {
            Random random = new Random();
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // This method checks user input
        public bool ValidateForm()
        {
            // check title
            if (reqTitle == null || reqTitle == "")
            {
                // extra check for length?
                MessageBox.Show("Please enter a title");
                return false;
            }
            // check statement
            if (reqStatement == null || reqStatement == "")
            {
                MessageBox.Show("Please enter a statement");
                return false;
            }
            // check at least 1 type selected
            if (requestTypesChecked.Count == 0)
            {
                MessageBox.Show("Please select at least one request type");
                return false;
            }
            // ! unecessary because default value, but just incase that changes
            if (reqPriority == null || reqPriority == "")
            {
                MessageBox.Show("Please select a priority");
                return false;
            }
            // check first name
            if (reqFName == null || reqFName == "")
            {
                MessageBox.Show("Please enter your first name");
                return false;
            }
            // check last name
            if (reqLName == null || reqLName == "")
            {
                MessageBox.Show("Please enter your last name");
                return false;
            }
            // check email
            if (reqEmail == null || reqEmail == "")
            {
                // TODO add regex check for email format
                MessageBox.Show("Please enter your email");
                return false;
            }
            // check contact
            if (reqContact == null || reqContact == "")
            {
                MessageBox.Show("Please enter your contact number");
                return false;
            }
            // if we passed all input checks, return true
            return true;
        }

        // This method validates the provided email
        public bool IsValidEmail(string email)
        {
            return new EmailAddressAttribute().IsValid(email);
        }

        // This is the title of the request
        public string ReqTitle
        {
            get { return reqTitle; }
            set
            {
                reqTitle = value;
                OnPropertyChanged("ReqTitle");
            }
        }

        // This is the problem statement of the request
        public string ReqStatement
        {
            get { return reqStatement; }
            set
            {
                reqStatement = value;
                OnPropertyChanged("ReqStatement");
            }
        }

        // This is the first name of the requester
        public string ReqFName
        {
            get { return reqFName; }
            set
            {
                reqFName = value;
                OnPropertyChanged("ReqFName");
            }
        }

        // This is the last name of the requester
        public string ReqLName
        {
            get { return reqLName; }
            set
            {
                reqLName = value;
                OnPropertyChanged("ReqLName");
            }
        }

        // This is the email of the requester
        public string ReqEmail
        {
            get { return reqEmail; }
            set
            {
                reqEmail = value;
                OnPropertyChanged("ReqEmail");
            }
        }

        // This is the contact number of the requester
        public string ReqContact
        {
            get { return reqContact; }
            set
            {
                reqContact = value;
                OnPropertyChanged("ReqContact");
            }
        }

        // This is true/false if the request is a tertiary degree requirment
        public bool IsTertiaryReq
        {
            get { return isTertiaryReq; }
            set
            {
                isTertiaryReq = value;
                OnPropertyChanged("IsTertiaryReq");
                Console.WriteLine("IsTertiaryReq: " + isTertiaryReq);
            }
        }
        public ObservableCollection<ReqTypes> RequestTypes
        {
            get
            {
                if (requestTypes == null)
                {
                    requestTypes = new ObservableCollection<ReqTypes>
                    {
                        new ReqTypes("Action Research", false),
                        new ReqTypes("Administration", false),
                        new ReqTypes("Advanced Analytics", false),
                        new ReqTypes("Applied research", false),
                        new ReqTypes("Behavioural Insights", false),
                        new ReqTypes("Business proposal", false),
                        new ReqTypes("Capability", false),
                        new ReqTypes("Case management", false),
                        new ReqTypes("Continuous improvement", false),
                        new ReqTypes("Data management", false),
                        new ReqTypes("Design", false),
                        new ReqTypes("Desktop Research", false),
                        new ReqTypes("Editing", false),
                        new ReqTypes("Evaluating a New or Existing practice", false),
                        new ReqTypes("Facilitation", false),
                        new ReqTypes("Facilities", false),
                        new ReqTypes("Frontline safety", false),
                        new ReqTypes("Illustration and/or document edit", false),
                        new ReqTypes("Information management", false),
                        new ReqTypes("Insights report", false),
                        new ReqTypes("Lessons identified", false),
                        new ReqTypes("Literature review", false),
                        new ReqTypes("My mini projects", false),
                        new ReqTypes("PHD", false),
                        new ReqTypes("PPP Review", false),
                        new ReqTypes("Partnerships", false),
                        new ReqTypes("People management", false),
                        new ReqTypes("Performance report", false),
                        new ReqTypes("Policy", false),
                        new ReqTypes("Presentation/roadshow/PowerPoint", false),
                        new ReqTypes("Problem-Driven research", false),
                        new ReqTypes("Process", false),
                        new ReqTypes("Profiling tool", false),
                        new ReqTypes("Project management", false),
                        new ReqTypes("Rapid Evidence review", false),
                        new ReqTypes("Real Estate building", false),
                        new ReqTypes("Service design", false),
                        new ReqTypes("Statistical baselining", false),
                        new ReqTypes("Strategy", false),
                        new ReqTypes("Survey", false),
                        new ReqTypes("Testing What is Working in Other Countries", false),
                        new ReqTypes("Theory-Driven research", false),
                        new ReqTypes("Tool development", false),
                        new ReqTypes("Training materials", false),
                        new ReqTypes("Upskilling EBPC Practitioners", false),
                        new ReqTypes("Workshop", false)
                    };
                }
                return requestTypes;
            }
        }

        //  Helper class for request types
        public class ReqTypes
        {
            public string Type { get; set; }
            public bool IsChecked { get; set; }

            // constructor
            public ReqTypes(string type, bool isChecked)
            {
                Type = type;
                IsChecked = isChecked;
            }
        }
    }
}