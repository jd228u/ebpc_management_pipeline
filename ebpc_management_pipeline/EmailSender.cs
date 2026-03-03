using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.Net.Mime;
using System.Data;
using ebpc_management_pipeline.Models;
using System.Windows;
using System.Configuration;

namespace ebpc_management_pipeline
{
    class EmailSender
    {
		// previously, working credentials were here - replaced this part before uploading my copy of the code
        private static readonly string senderEmail = ConfigurationManager.AppSettings["SmtpSenderEmail"] ?? "REPLACE_ME";
        private static readonly string senderPassword = ConfigurationManager.AppSettings["SmtpSenderPassword"] ?? "REPLACE_ME";
        
        // !WARNING
        // implementing email responses to non-existent/random email addresses will get the team account banned for spam
        // either direct the email to the team i outlook account or use your own email for testing responses
        private static readonly string testEmail = "";

        public static DataTable dt { get; private set; }

        /// <summary>
        /// Method to send an email response to confirm receipt of a submitted request
        /// </summary>
        /// <param name="email">The requesters email</param>
        /// <param name="firstname">The requesters first name</param>
        /// <param name="requestTitle">The title of the request</param>
        /// <param name="searchCode">The search code for the request</param>
        public static void SendRequestSubmitEmail(string email, string firstname, string requestTitle, string searchCode)
        {
            // TODO use more details of the request in the body text
            // TODO eventually use the submitted email address
            try
            {
                SmtpClient SmtpServer = new SmtpClient("smtp-mail.outlook.com ")
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                System.Net.NetworkCredential credentials =
                            new System.Net.NetworkCredential(senderEmail, senderPassword);
                SmtpServer.EnableSsl = true;
                SmtpServer.Credentials = credentials;

                MailMessage message = new MailMessage(senderEmail, testEmail)
                {
                    Subject = "EBPC Request Received: " + requestTitle,
                    Body = "Hello " + firstname + ",\n\n" +
                    "Your request \"" + requestTitle + "\" has been received for processing by the EBPC Team." + "\n\n" +
                    "You will receive an email update when your request is processed." + "\n\n" +
                    "Use the code [ " + searchCode + " ] on the main page of the EBPC Request Manager for more information about your request." + "\n\n" +
                    "Kind regards,\n EBPC Team"
                };
                SmtpServer.Send(message);
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR sending email: " + e);
            }
        }

        /// <summary>
        /// Method to send an email response to confirm acceptance of a submitted request
        /// </summary>
        /// <param name="request">The specificed request</param>
        /// <param name="projectManager">The project manager assigned to the request</param>
        public static void AcceptedAndAssigned(Models.Request request, ProjectManager projectManager)
        {
            // TODO eventually use the correct email address of the requester
            try
            {
                SmtpClient SmtpServer = new SmtpClient("smtp-mail.outlook.com ")
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                System.Net.NetworkCredential credentials =
                            new System.Net.NetworkCredential(senderEmail, senderPassword);
                SmtpServer.EnableSsl = true;
                SmtpServer.Credentials = credentials;

                string reqFirstname = GetFirstName(request.RequesterEmail);
                string reqLastname = GetLastName(request.RequesterEmail);
                string reqPhoneNum = GetReqphoneNum(request.RequesterEmail);

                MailMessage reqMsg = new MailMessage(senderEmail, testEmail)
                {
                    Subject = "EBPC Request Accepted and Assigned: " + request.Title,
                    Body = "Hello " + reqFirstname + ",\n\n" +
                    "Your request \"" + request.Title + "\" has been accepted by the EBPC Team." + "\n\n" +
                    "You will receive an email update when your request is processed by the assigned Project Manager " + projectManager.FirstName +
                     " " + projectManager.LastName + ".\n\n" +
                     projectManager.FirstName + " should be in contact soon and can be reached at " + projectManager.Email + "\n\n" +
                    "Use the code [ " + request.SearchCode + " ] on the main page of the EBPC Request Manager for more information about your request." + "\n\n" +
                    "Kind regards,\n EBPC Team"
                };
                SmtpServer.Send(reqMsg);

                MailMessage pmMsg = new MailMessage(senderEmail, testEmail)
                {
                    Subject = "EBPC Request Assigned to you: " + request.Title,
                    Body = "Hello " + projectManager.FirstName + ",\n\n" +
                    "The request \"" + request.Title + "\" has been assigned to you by the EBPC Team." + "\n\n" +
                    "Request Details: " + "\n" +
                    "Title: " + request.Title + "\n" +
                    "Description: " + request.Description + "\n" +
                    "Priority: " + request.Priority + "\n\n" +
                    "Requester Details: " + "\n" +
                    "Name: " + reqFirstname + " " + reqLastname + "\n" +
                    "Email: " + request.RequesterEmail + "\n" +
                    "Phone: " + reqPhoneNum +"\n\n" +

                    "Please contact " + reqFirstname + " to follow up on this information request.\n\n" +
                    "Kind regards,\n EBPC Team"
                };
                SmtpServer.Send(pmMsg);

                // display a message to confirm that the requester and project manager have been sent emails
                MessageBox.Show("Emails have been sent to the requester and project manager to confirm that the request has been accepted and assigned");

            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR sending email: " + e);
            }
        }
        
        /// <summary>
        /// Get the firstname associated with a requester's email
        /// </summary>
        /// <param name="email">The requesters email</param>
        public static string GetFirstName(string email)
        {
            string fnameQuery = "SELECT firstname FROM Requester WHERE email = '" + email + "'";
            dt = MySQL.selectQuery(fnameQuery);
            string firstname = dt.Rows[0]["firstname"].ToString();
            return firstname;
        }

        /// <summary>
        /// Get the lastname associated with a requester's email
        /// </summary>
        /// <param name="email">The requesters email</param>
        public static string GetLastName(string email)
        {
            string lnameQuery = "SELECT lastname FROM Requester WHERE email = '" + email + "'";
            dt = MySQL.selectQuery(lnameQuery);
            string lastname = dt.Rows[0]["lastname"].ToString();
            return lastname;
        }

        /// <summary>
        /// Get the phone number associated with a requester's email
        /// </summary>
        /// <param name="email">The requesters email</param>
        public static string GetReqphoneNum(string email)
        {
            string phoneNumQuery = "SELECT phoneNum FROM Requester WHERE email = '" + email + "'";
            dt = MySQL.selectQuery(phoneNumQuery);
            string phoneNum = dt.Rows[0]["phoneNum"].ToString();
            return phoneNum;
        }

        /// <summary>
        /// Send an email to the requester to notify rejection of their request and the reason.
        /// </summary>
        /// <param name="request">The specified submitted request</param>
        /// <param name="reason">The reason that the request was rejected by the EBPC team</param>
        public static void Rejection(Request request, string reason)
        {
            // TODO eventually use the correct email address of the requester
            try
            {
                SmtpClient SmtpServer = new SmtpClient("smtp-mail.outlook.com ")
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                System.Net.NetworkCredential credentials =
                            new System.Net.NetworkCredential(senderEmail, senderPassword);
                SmtpServer.EnableSsl = true;
                SmtpServer.Credentials = credentials;

                string reqFirstname = GetFirstName(request.RequesterEmail);

                MailMessage rejectMsg = new MailMessage(senderEmail, testEmail)
                {
                    Subject = "EBPC Request Rejected: " + request.Title,
                    Body = "Hello " + reqFirstname + ",\n\n" +
                    "Your request \"" + request.Title + "\" has been rejected by the EBPC Team." + "\n\n" +
                    "The reason your request has been rejected is because: " + "\n\n" + reason + "\n\n" +
                    "Please feel welcome to submit a new request with us." + "\n\n" +
                    "Kind regards,\n EBPC Team"
                };
                SmtpServer.Send(rejectMsg);
                // display a message to confirm that the requester will receive a confirmation email
                MessageBox.Show("An email has been sent to " + reqFirstname + " to confirm rejection of their request.");

            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR sending email: " + e);
            }
        }

        /// <summary>
        /// Method to send an email to the requester notifying them that additional information is required to processes their request.
        /// </summary>
        /// <param name="request">The specified request</param>
        /// <param name="selectedCategory">The category of information that is required</param>
        /// <param name="comments">Extra / optional comments provided by the EPBC team for the requester</param>
        public static void AdditionalInfo(Request request, string selectedCategory, string comments)
        {
            // TODO eventually use the email address of the requester
            try
            {
                SmtpClient SmtpServer = new SmtpClient("smtp-mail.outlook.com ")
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                System.Net.NetworkCredential credentials =
                            new System.Net.NetworkCredential(senderEmail, senderPassword);
                SmtpServer.EnableSsl = true;
                SmtpServer.Credentials = credentials;

                string reqFirstname = GetFirstName(request.RequesterEmail);
                string extraComments = CheckComments(comments);

                MailMessage message = new MailMessage(senderEmail, testEmail)
                {
                    Subject = "EBPC More info required for request: " + request.Title,
                    Body = "Hello " + reqFirstname + ",\n\n" +
                    "Your request \"" + request.Title + "\" requires more information for us to progress processing." + "\n\n" +

                    "The information required is: " + selectedCategory + "\n" +
                    extraComments +
                    "Please use the code [ " + request.SearchCode + " ] on the main page of the EBPC Request Manager to submit this extra information." + "\n\n" +
                    "Kind regards,\n EBPC Team"
                };
                SmtpServer.Send(message);
                // display confirmation message
                MessageBox.Show("An email has been sent to " + reqFirstname + " to notify them that more information is required for their request.");
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR sending email: " + e);
            }
        }

        /// <summary>
        /// Helper method to only mention extra comments provided if the EBPC team has included them.
        /// </summary>
        /// <param name="comments">The comments provided</param>
        private static string CheckComments(string comments)
        {
            if (comments != "")
            {
                return "Extra comments provided:  " + comments + "\n\n\n";
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// Generic email method that sends to the specified email address
        /// </summary>
        public static void SendEmail(string email, string subject, string body)
        {
            try
            {
                SmtpClient SmtpServer = new SmtpClient("smtp-mail.outlook.com ")
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false
                };
                System.Net.NetworkCredential credentials =
                            new System.Net.NetworkCredential(senderEmail, senderPassword);
                SmtpServer.EnableSsl = true;
                SmtpServer.Credentials = credentials;

                MailMessage message = new MailMessage(senderEmail, email)
                {
                    Subject = subject,
                    Body = body
                };
                SmtpServer.Send(message);
            }
            catch (Exception e)
            {
                Console.WriteLine("ERROR sending email: " + e);
            }
        }

        // Send reset code to the requester
        public static void SendResetCode(string email, string code)
        {
            // redirect email to our shared email address for testing purposes
            email = senderEmail;
            
            string subject = "EBPC Password Reset";
            string body = "Hello,\n\n" +
                "You have requested a password reset for your EBPC account. Please use the following code to reset your password: " + code + "\n\n" +
                "Kind regards,\n EBPC Team";
            SendEmail(email, subject, body);
        }
    }
}
