using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using ebpc_management_pipeline.Models;
using Ubiety.Dns.Core;
using Request = ebpc_management_pipeline.Models.Request;
using System.Windows.Media;

namespace ebpc_management_pipeline.ViewModels
{
    class EditViewModel : Page
    {
        private readonly string searchCode;
        private readonly string requestID;
        private string reqTitle;
        private string reqStatement;
        private string reqFName;
        private string reqLName;
        private string reqEmail;
        private string reqContact;
        private bool isTertiaryReq;
        private readonly EditWindow window;  // reference to the current window
        private ObservableCollection<ReqTypes> requestListCollection;
        private List<string> editedReqCategories;
        
        private bool isLow;
        private bool isMedium;
        private bool isHigh;
        private bool isCritical;
        private string reqPriority;

        public EditViewModel(EditWindow window, Request searchedRequest)
        {
            #region hidefindetails
            this.window = window;
            requestID = searchedRequest.RequestID;
            searchCode = searchedRequest.SearchCode;
            ReqTitle = searchedRequest.Title;
            reqStatement = searchedRequest.Description;
            string[] requesterDetails = GetRequesterDetails(searchedRequest);
            // set the requester details
            reqEmail = requesterDetails[0];
            reqFName = requesterDetails[1];
            reqLName = requesterDetails[2];
            reqContact = requesterDetails[3];
            IsTertiaryReq = ConvertDegreeRequirement(searchedRequest);
            #endregion
            // get the priority of the searched request
            reqPriority = FormatPriority(searchedRequest.Priority);
            //Console.WriteLine("Priority from DB =" + reqPriority);

            SetPriority(reqPriority);
            #region hidestuff
            
            // the list of old categories
            List<string> oldCategories = new List<string>();
            
            // get the categories from the database
            DataTable dt2 = MySQL.selectQuery("SELECT * FROM RequestHasCategory WHERE requestID = '" + searchedRequest.RequestID + "'");
            //Console.WriteLine("This request has [" + dt2.Rows.Count + "] request types added to it previously");
            
            // add the categories to the list
            foreach (DataRow row in dt2.Rows)
            {
                // get the category name from the row
                string categoryName = row["categoryName"].ToString();
                oldCategories.Add(categoryName);
            }

            // for each item in  the the list of oldcategories print the category name
            foreach (string category in oldCategories)
            {
                //Console.WriteLine("Old category: " + category);
            }

            requestListCollection = OldRequestTypes(oldCategories);
            #endregion
        }

        // selects the correct priority to select from the searched request
        private void SetPriority(string priority)
        {
            //Console.WriteLine("Priority is " + priority);
            if (priority == "Low")
            {
                //Console.WriteLine("Matched LOW");
                isLow = true;
            }
            else if(priority == "Medium")
            {
                //Console.WriteLine("Matched MEDIUM");
                isMedium = true;
            }
            else if (priority == "High")
            {
                //Console.WriteLine("Matched HIGH");
                isHigh = true;
            }
            else if (priority == "Critical")
            {
                //Console.WriteLine("Matched CRITICAL");
                isCritical = true;
            }
        }

        // helps get the priority name from the view
        public ICommand PriorityCommand => new UIHelpers.RelayCommand(Priority);

        // This method is called when the user selects a priority
        private void Priority(object param)
        {
            reqPriority = param.ToString();
            //Console.WriteLine("Priority changed to: " + param.ToString());
        }

        protected bool SetProperty<T>(ref T field, T newValue)
        {
            if (!Equals(field, newValue))
            {
                field = newValue;
                return true;
            }
            return false;
        }

        public bool IsLow
        {
            get => isLow;
            set => SetProperty(ref isLow, value);
        }

        public bool IsMedium
        {
            get => isMedium;
            set => SetProperty(ref isMedium, value);
        }

        public bool IsHigh
        {
            get => isHigh;
            set => SetProperty(ref isHigh, value);
        }

        public bool IsCritical
        {
            get => isCritical;
            set => SetProperty(ref isCritical, value);
        }
        #region complete

        // helper method to format the priorty 
        private string FormatPriority(string priority)
        {
            // Convert priority case to title case
            reqPriority = char.ToUpper(priority.First()) + priority.Substring(1).ToLower();
            return reqPriority;
        }

        // set the fields for the old request types
        // very bad code, but it works
        private ObservableCollection<ReqTypes> OldRequestTypes(List<string> oldCategories)
        {
            requestListCollection = new ObservableCollection<ReqTypes>
                    {
                        new ReqTypes("Action Research", oldCategories.Contains("Action Research")),
                        new ReqTypes("Administration", oldCategories.Contains("Administration")),
                        new ReqTypes("Advanced Analytics", oldCategories.Contains("Advanced Analytics")),
                        new ReqTypes("Applied research", oldCategories.Contains("Applied research")),
                        new ReqTypes("Behavioural Insights", oldCategories.Contains("Behavioural Insights")),
                        new ReqTypes("Business proposal", oldCategories.Contains("Business proposal")),
                        new ReqTypes("Capability", oldCategories.Contains("Capability")),
                        new ReqTypes("Case management", oldCategories.Contains("Case management")),
                        new ReqTypes("Continuous improvement", oldCategories.Contains("Continuous improvement")),
                        new ReqTypes("Data management", oldCategories.Contains("Data management")),
                        new ReqTypes("Design", oldCategories.Contains("Design")),
                        new ReqTypes("Desktop Research", oldCategories.Contains("Desktop Research")),
                        new ReqTypes("Editing", oldCategories.Contains("Editing")),
                        new ReqTypes("Evaluating a New or Existing practice", oldCategories.Contains("Evaluating a New or Existing practice")),
                        new ReqTypes("Facilitation", oldCategories.Contains("Facilitation")),
                        new ReqTypes("Facilities", oldCategories.Contains("Facilities")),
                        new ReqTypes("Frontline safety", oldCategories.Contains("Frontline safety")),
                        new ReqTypes("Illustration and/or document edit", oldCategories.Contains("Illustration and/or document edit")),
                        new ReqTypes("Information management", oldCategories.Contains("Information management")),
                        new ReqTypes("Insights report", oldCategories.Contains("Insights report")),
                        new ReqTypes("Lessons identified", oldCategories.Contains("Lessons identified")),
                        new ReqTypes("Literature review", oldCategories.Contains("Literature review")),
                        new ReqTypes("My mini projects", oldCategories.Contains("My mini projects")),
                        new ReqTypes("PHD", oldCategories.Contains("PHD")),
                        new ReqTypes("PPP Review", oldCategories.Contains("PPP Review")),
                        new ReqTypes("Partnerships", oldCategories.Contains("Partnerships")),
                        new ReqTypes("People management", oldCategories.Contains("People management")),
                        new ReqTypes("Performance report", oldCategories.Contains("Performance report")),
                        new ReqTypes("Policy", oldCategories.Contains("Policy")),
                        new ReqTypes("Presentation/roadshow/PowerPoint", oldCategories.Contains("Presentation/roadshow/PowerPoint")),
                        new ReqTypes("Problem-Driven research", oldCategories.Contains("Problem-Driven research")),
                        new ReqTypes("Process", oldCategories.Contains("Process")),
                        new ReqTypes("Profiling tool", oldCategories.Contains("Profiling tool")),
                        new ReqTypes("Project management", oldCategories.Contains("Project management")),
                        new ReqTypes("Rapid Evidence review", oldCategories.Contains("Rapid Evidence review")),
                        new ReqTypes("Real Estate building", oldCategories.Contains("Real Estate building")),
                        new ReqTypes("Service design", oldCategories.Contains("Service design")),
                        new ReqTypes("Statistical baselining", oldCategories.Contains("Statistical baselining")),
                        new ReqTypes("Strategy", oldCategories.Contains("Strategy")),
                        new ReqTypes("Survey", oldCategories.Contains("Survey")),
                        new ReqTypes("Testing What is Working in Other Countries", oldCategories.Contains("Testing What is Working in Other Countries")),
                        new ReqTypes("Theory-Driven research", oldCategories.Contains("Theory-Driven research")),
                        new ReqTypes("Tool development", oldCategories.Contains("Tool development")),
                        new ReqTypes("Training materials", oldCategories.Contains("Training materials")),
                        new ReqTypes("Upskilling EBPC Practitioners", oldCategories.Contains("Upskilling EBPC Practitioners")),
                        new ReqTypes("Workshop", oldCategories.Contains("Workshop")),
                    };

            return requestListCollection;
        }

        // This method is called when the user's clicks the Submit Edit Request button.
        private void Submit(object param)
        {
            #region hidesubmit
            editedReqCategories = new List<string>(); // create a new list for the edited categories
            // get checked request types
            foreach (var item in requestListCollection)
            {
                if (item.IsChecked)
                {
                    editedReqCategories.Add(item.Type); // add the type to the list                 
                    Console.WriteLine("!!!!!!!!You checked: " + item.Type); // test output
                }
            }
            //Console.WriteLine(editedReqCategories.Count + " MANY ITEMS IN THE EDITED CATEGORIES LIST");
            // Validate the form
            if (ValidateForm())
            {
                Console.WriteLine("Form PASSED");

                if (IsValidEmail(reqEmail))
                {
                    Console.WriteLine("Email PASSED");

                    // if the requester email doesn't exist, add a new requester row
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
                        // TODO test this
                        // if the email exists, update any other details they may have changed
                        string updateUser = "UPDATE Requester SET firstname='" + reqFName + "'," +
                                                "lastname = '" + reqLName + "'," +
                                                "phoneNum = '" + reqContact + "' " +
                                                " WHERE email='" + reqEmail + "'";
                        Console.WriteLine("Update User QUERY: " + updateUser);
                        MySQL.executeQuery(updateUser);
                    }

                    //Confirm changes
                    MessageBoxResult result = MessageBox.Show("Are you sure you want to edit this request?", "Edit Request", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    // if the user is sure they want to cancel
                    if (result == MessageBoxResult.Yes)
                    {
                        // formats date of request
                        DateTime myDateTime = DateTime.Now;
                        string sqlFormattedDate = myDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff");
                        // convert bool degRequirement to 0 or 1
                        int degRequirement = isTertiaryReq ? 1 : 0;

                        //Console.WriteLine("^^^^^^^^^^^^^^^^^^^^^^^^^Priority being submitted to DB = " + reqPriority);
                        string updateRequest = "UPDATE Request SET title='" + reqTitle + "'," +
                            "description = '" + reqStatement + "'," +
                            "submitDate = '" + sqlFormattedDate + "'," +
                            "priority = '" + reqPriority + "'," +
                            "status = 'pending'," +
                            "degreeRequirement = '" + degRequirement + "'," +
                            "requesterEmail = '" + reqEmail + "'" +
                            " WHERE searchCode='" + searchCode + "'";
                        Console.WriteLine("Update QUERY: " + updateRequest);
                        MySQL.executeQuery(updateRequest);
                        // Delete all previous categories associated with the request
                        string removePreviousCategories = "DELETE FROM RequestHasCategory WHERE requestID = '" + requestID + "'";
                        MySQL.executeQuery(removePreviousCategories);
                        #endregion
                        // Insert the new categories
                        foreach (String c in editedReqCategories)
                        {
                            string query = "insert into RequestHasCategory values ('" + requestID + "', '" + c + "')";
                            Console.WriteLine("Category insert query= " + query);
                            MySQL.executeQuery(query);
                        }

                        //Log activity
                        new Activity("Requester", "editRequest", reqEmail, requestID, "");
                        ActivityLogViewModel.Refresh();

                        MessageBox.Show("Your edited request has been submitted");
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
        }
        public ObservableCollection<ReqTypes> RequestTypes
        {
            get
            {
                if (requestListCollection == null)
                {
                    requestListCollection = new ObservableCollection<ReqTypes>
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
                        new ReqTypes("Tool developement", false),
                        new ReqTypes("Training materials", false),
                        new ReqTypes("Upskilling EBPC Practitioners", false),
                        new ReqTypes("Workshop", false)
                    };
                }
                return requestListCollection;
            }
        }

        
        // converts the binary degree requirement field to bool
        private bool ConvertDegreeRequirement(Request searchedRequest)
        {
            if (Int32.Parse(searchedRequest.DegreeRequirement) == 1)
            {
                return true;
            }
            return false;
        }

        // Extracts the requester details from the searched request info
        private string[] GetRequesterDetails(Request searchedRequest)
        {
            // get the requesters details
            DataTable dt = MySQL.selectQuery("SELECT * FROM Requester, Request WHERE email = '" +
                searchedRequest.RequesterEmail + "' AND requestid = '" + searchedRequest.RequestID + "'");
            return dt.Rows[0].ItemArray.Select(x => x.ToString()).ToArray();
        }
        // This is true/false if the request is a tertiary degree requirment
        public bool IsTertiaryReq
        {
            get { return isTertiaryReq; }
            set
            {
                isTertiaryReq = value;
                OnPropertyChanged("IsTertiaryReq");
                //Console.WriteLine("IsTertiaryReq: " + isTertiaryReq);
            }
        }
        public EditViewModel()
        {

        }
        public ICommand SubmitCommand => new UIHelpers.RelayCommand(Submit);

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
            if (editedReqCategories.Count == 0)
            {
                MessageBox.Show("Please select at least one request type");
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
        #endregion
    }
}