using ebpc_management_pipeline.Models;
using ebpc_management_pipeline.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Ubiety.Dns.Core;

namespace ebpc_management_pipeline.ResponseViewModels
{
    class AddNoteViewModel : ResponsePage
    {
        private string savedNote;
        private Models.Request selectedRequest;
        public AddNoteViewModel(Models.Request request) : base(request)
        {
            // populate the text field with the current note if it exists
            savedNote = GetSavedNote(request);
            selectedRequest = request;
        }

        // method to get a saved note from the db if it exists
        // else return an empty string
        private string GetSavedNote(Models.Request request)
        {
            string note = "";

            // check if a note exists for this requestID
            // if it does, return it
            // else return an empty string
            string query = "SELECT * FROM Note WHERE requestID = '" + request.RequestID + "'";
            Console.WriteLine("Query to get saved note: " + query);
            DataTable dt = MySQL.selectQuery(query);
            Console.WriteLine("dt.Rows.Count: " + dt.Rows.Count);           
            if (dt.Rows.Count > 0)
            {
                note = dt.Rows[0]["body"].ToString();
                Console.WriteLine("Saved note is: " + note);
                return note;
            }
            else
            {
                {
                    Console.WriteLine("No saved note for this request");
                    return note;
                }
            }          
        }

        // This is note text
        public string Note
        {
            get { return savedNote; }
            set
            {
                savedNote = value;
                OnPropertyChanged("savedNote");
                Console.WriteLine("Note: " + savedNote);
            }
        }

        public ICommand AddNoteCommand => new UIHelpers.RelayCommand(AddNote);

        // method for saving a note
        private void AddNote(object param)
        {
            try 
            {
                Console.WriteLine("Adding note: {0}", Note);
                string query = "SELECT * FROM Note WHERE requestID = '" + selectedRequest.RequestID + "'";
                Console.WriteLine("Query to check if note exists: " + query);
                DataTable dt = MySQL.selectQuery(query);
                Console.WriteLine("dt.Rows.Count: " + dt.Rows.Count);
                if (dt.Rows.Count > 0)
                {
                    // if a note did exist, update the saved note body, date and current admin email
                    Console.WriteLine("Updating note");
                    string updateQuery = "UPDATE Note SET body = '" + Note + "', date = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', admin = '" + LoggedInUser.Email + "' WHERE requestID = '" + selectedRequest.RequestID + "'";
                    Console.WriteLine("Query to update note: " + updateQuery);
                    MySQL.executeQuery(updateQuery);
                }
                else
                {
                    // if a note didn't exist for the request, create a new note
                    // generate a new noteID
                    string noteID = GenerateNoteID();
                    string subject = request.Title;
                    string body = Note;
                    string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string requestID = request.RequestID;
                    string adminEmail = LoggedInUser.Email;
                    string addNoteQuery = "INSERT INTO Note (noteID, subject, body, date, requestID, admin) VALUES ('" + noteID + "', '" + subject + "', '" + body + "', '" + date + "', '" + requestID + "', '" + adminEmail + "')";
                    MySQL.executeQuery(addNoteQuery);
                    Console.WriteLine("Query to insert note: " + addNoteQuery);

                    // Log activity
                    new Activity(LoggedInUser.PermissionType, "addnote", LoggedInUser.Email, request.RequestID, noteID);
                    ActivityLogViewModel.Refresh();
                }
                // display confirmation message that the note was saved
                MessageBox.Show("Note saved successfully", "Note saved", MessageBoxButton.OK, MessageBoxImage.Information);
                OnRequestClose();
            }
            catch (Exception e) {
                Console.WriteLine("Error: " + e);
            }
        }

        // method to generate a new noteID
        private string GenerateNoteID()
        {
            string noteID = "NT-"; // prefix
            // get the last noteID from the database         
            DataTable dt = new DataTable();
            dt = MySQL.selectQuery("Select count(*) AS count FROM Note");

            // workaround if number of rows in note table is 0
            int count;
            
            if (dt == null || dt.Rows[0]["count"].ToString() == "0")
            {
                count = 0;
            }
            else
            {
                // convert the count to an int
                count = Convert.ToInt32(dt.Rows[0]["count"]);
            }
            // increment the count by 1 to simulate 'next linear id'
            count++;

            if (dt == null || dt.Rows[0]["count"].ToString() == "0")
            {
                // do nothing
            }
            else
            {
                // check if this noteID exists in the database
                while (MySQL.selectQuery("Select * FROM Note WHERE noteID = '" + noteID + count + "'").Rows.Count > 0)
                {
                    Console.WriteLine("QUERY to check for a noteID = " + "Select * FROM Note WHERE noteID = '" + noteID + count + "'");
                    // if it does, increment the count by 1
                    count++;
                }
            }
            return noteID + count;
        }
    }
}
