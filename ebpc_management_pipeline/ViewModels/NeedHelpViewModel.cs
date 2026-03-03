using ebpc_management_pipeline.Models;
using System;
using System.Data;
using System.Windows;
using System.Windows.Input;

namespace ebpc_management_pipeline.ViewModels
{
    class NeedHelpViewModel : Page
    {
        // fields from form
        private string email;
        private string codeProvided;
        private string codeSent;
        private string userPassword;
        private bool codeMatch = false;
        private NeedHelpWindow window;  // reference to the current window

        // vis options Collapsed, Hidden, Visible
        private string emailVisibility = "Visible";
        private string codeVisibility = "Collapsed";
        private string pwVisibility = "Collapsed";

        // constructor
        public NeedHelpViewModel(NeedHelpWindow window)
        {
            this.window = window;
        }

        public ICommand SubmitEmailCommand => new UIHelpers.RelayCommand(SubmitEmail);
        public ICommand SubmitCodeCommand => new UIHelpers.RelayCommand(SubmitCode);
        public ICommand SavePWCommand => new UIHelpers.RelayCommand(SavePW);

        // method invoked when the user clicks 'submit email' button
        private void SubmitEmail(object param)
        {
            Console.WriteLine("SubmitEmail was clicked!");

            // check if email is in database (admin/triage only)
            // if it is, send email with code
            // if not, display error message

            try
            {
                // check if the email is in the admin  and traige table
                DataTable dt = MySQL.selectQuery("SELECT * FROM User WHERE email = '" + email + "'");
                // if dt is in neither table, then the email is not in the database
                if (dt == null)
                {
                    // display error message
                    MessageBox.Show("The email you entered does not belong to an existing user. Please try again.", "Invalid email", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }  
                else
                {
                    string code = GenerateCode();
                    codeSent = code; // save the code that was sent
                    EmailSender.SendResetCode(email, code);
                    EmailVisibility = "Collapsed";
                    CodeVisibility = "Visible";
                    MessageBox.Show("An email has been sent to " + email + " with a code. Please enter the code below.");
                }        
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception thrown in SubmitEmail");
                Console.WriteLine(ex.Message);
                return;
            }
        }

        // method invoked when the user clicks 'submit code' button
        private void SubmitCode(object param)
        {
            Console.WriteLine("SubmitCode was clicked!");
            if (codeProvided == codeSent)
            {
                MessageBox.Show("Code was correct! Please enter a new password.");
                PWVisibility = "Visible";
                CodeVisibility = "Collapsed";
                codeMatch = true;
            }
            else
            {
                MessageBox.Show("Code was incorrect. Please try again.");
                codeMatch = false;
            }
        }
        
        // method invoked when the user clicks 'save password' button
        private void SavePW(object param)
        {
            if (codeMatch) {
                try
                {
                    Console.WriteLine("SavePW was clicked!");
                    // update the password in the database
                    // check if email is in the admin or triage table
                    string emailExistsQuery = "SELECT * FROM User WHERE email = '" + Email + "'";
                    DataTable emailExists = MySQL.selectQuery(emailExistsQuery);
                    if (emailExists != null)
                    {
                        try
                        {
                            // email is in the triage table
                            string updateQuery = "UPDATE User SET password = '" + userPassword + "' WHERE email = '" + email + "'";
                            MySQL.executeQuery(updateQuery);
                            MessageBox.Show("Password successfully updated!");
                            window.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Exception thrown in SavePW");
                            Console.WriteLine(ex.Message);
                            return;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception thrown in SavePW");
                    Console.WriteLine(ex.Message);
                    return;
                }
            }
            else
            {
                // display message that a matching code has not been entered
                MessageBox.Show("You must submit a code before resetting your password!");       
            }
        }

        // method to generate 6 digit code
        private string GenerateCode()
        {
            Random random = new Random();
            string code = random.Next(100000, 999999).ToString();
            Console.WriteLine("Code generated: " + code);
            return code;
        }


        // set email visibility
        public string EmailVisibility
        {
            get { return emailVisibility; }
            set
            {
                emailVisibility = value;
                OnPropertyChanged("EmailVisibility");
            }
        }

        // set code visibility
        public string CodeVisibility
        {
            get { return codeVisibility; }
            set
            {
                codeVisibility = value;
                OnPropertyChanged("CodeVisibility");
            }
        }

        // set password visibility
        public string PWVisibility
        {
            get { return pwVisibility; }
            set
            {
                pwVisibility = value;
                OnPropertyChanged("PWVisibility");
            }
        }

        // get email from the form
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                OnPropertyChanged("Email");
            }
        }

        // get code from the form
        public string CodeProvided
        {
            get { return codeProvided; }
            set
            {
                codeProvided = value;
                OnPropertyChanged("Code");
            }
        }

        // get password from the form
        public string UserPassword
        {
            get { return userPassword; }
            set
            {
                userPassword = value;
                OnPropertyChanged("UserPassword");
            }
        }
    }
}
