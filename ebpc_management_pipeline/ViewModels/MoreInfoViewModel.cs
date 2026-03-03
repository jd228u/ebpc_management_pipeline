using ebpc_management_pipeline.Models;
using System;
using System.Data;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;

namespace ebpc_management_pipeline.ViewModels
{
    class MoreInfoViewModel : Page
    {
        private Request searchedRequest;
        // relevant details provided to the form
        private string reqTitle = "";
        private string reqDesc = "";
        private string infoCat = "";
        private string comment = "";
        // text input from requester
        private string moreInfoSubmitted; 

        // constructor
        public MoreInfoViewModel(Request searchedRequest)
        {
            this.searchedRequest = searchedRequest;
            this.reqTitle = searchedRequest.Title;
            this.reqDesc = searchedRequest.Description;
            // query to get category of info required
            this.infoCat = GetInfoCategory(searchedRequest.RequestID);
            Console.WriteLine("Info category: " + infoCat);
            // query to get comment added by EPBC team when requesting more info
            this.comment = GetComment(searchedRequest.RequestID);
        }

        /// <summary>
        /// Gets any additional comments provided with the request for additional info
        /// </summary>
        /// <param name="requestID">The requestID of the specified request</param>
        private string GetComment(string requestID)
        {
            string comment = "";
            try
            {
                string commentQuery = "SELECT comments FROM MoreInfoRequired WHERE requestID = '" + requestID + "'";
                Console.WriteLine("Query to get comment: " + commentQuery);
                DataTable dt = MySQL.selectQuery(commentQuery);
                if (dt.Rows.Count > 0)
                {
                    // return the textfrom the comments column
                    comment = dt.Rows[0]["comments"].ToString();
                    return comment;
                }
                // else assume no comment was provided, so return an empty string
                return comment;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error getting comment: " + e.Message);
                return comment;
            }
        }

        /// <summary>
        /// Gets the category of information required from the database
        /// </summary>
        /// <param name="requestID">The requestID for the specified request</param>
        private string GetInfoCategory(string requestID)
        {
            string categoryName = "";
            try
            {
                string catQuery = "SELECT infoCategory FROM MoreInfoRequired WHERE requestID = '" + requestID + "'";
                Console.WriteLine("Query to get category of info required: " + catQuery);
                DataTable dt = MySQL.selectQuery(catQuery);
                categoryName = dt.Rows[0]["infoCategory"].ToString();
                return categoryName;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error getting category of info required: " + e.Message);
            }
            return categoryName;
        }

        public ICommand SubmitCommand => new UIHelpers.RelayCommand(Submit);

        // method invoked when the user clicks the submit button to submit the required information
        private void Submit(object param)
        {
            try
            {
                // get the information from the view
                string infoFromRequester = moreInfoSubmitted;
                // update the moreinforequired table in the database
                string updateQuery = "UPDATE MoreInfoRequired SET infoProvided = '" + infoFromRequester + "', dateProvided = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "' WHERE requestID = '" + searchedRequest.RequestID + "'";
                Console.WriteLine("Query to update moreinforequired table: " + updateQuery);
                MySQL.executeQuery(updateQuery);
                MessageBox.Show("Thank you for providing the requested information. The request will now be reviewed by the EPBC team.", "Information Submitted", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception e)
            {
                Console.WriteLine("Error submitting information: " + e.Message);
            }
        }

        // the information that the requester submitted to the form
        public string MoreInfoSubmitted
        {
            get { return moreInfoSubmitted; }
            set
            {
                moreInfoSubmitted = value.Trim();
                OnPropertyChanged("MoreInfoSubmitted");
                Console.WriteLine("MoreInfoSubmitted: " + moreInfoSubmitted);
            }
        }
        
        // the title of the relevant request
        public string ReqTitle
        {
            get { return reqTitle; }
            set
            {
                reqTitle = value;
                OnPropertyChanged("ReqTitle");
                Console.WriteLine("ReqTitle set to: " + ReqTitle);
            }
        }

        // the description of the relevant request
        public string ReqDesc
        {
            get { return reqDesc; }
            set
            {
                reqDesc = value;
                OnPropertyChanged("ReqDesc");
                Console.WriteLine("ReqDesc set to: " + ReqDesc);
            }
        }
        
        // gets the category of infoCat
        public string InfoCat
        {
            get { return infoCat; }
            set
            {
                infoCat = value;
                OnPropertyChanged("InfoCat");
                Console.WriteLine("InfoCat set to: " + InfoCat);
            }
        }

        // gets the additional comments provided by EBPC
        public string Comment
        {
            get { return comment; }
            set
            {
                comment = value;
                OnPropertyChanged("Comment");
                Console.WriteLine("Comment set to: " + Comment);
            }
        }

    }
}