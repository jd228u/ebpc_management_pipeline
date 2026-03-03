using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ebpc_management_pipeline.Models;

namespace ebpc_management_pipeline
{
    class RequestDatabaseController
    {
        public static IEnumerable<Request> GetRequests()
        {
            DataTable dt = MySQL.selectQuery("select * from Request");
            
            foreach (DataRow row in dt.Rows)
                yield return GetRequestFromRow(row);
        }

        public static Request SearchRequest(string searchCode)
        {
            // Find request in database using search code
            Request result = null;
            DataTable dt = MySQL.selectQuery("select * from Request where searchCode='" + searchCode + "'");

            if (dt == null)
                MessageBox.Show("Please check you are connected to the internet.", "Failed to connect", MessageBoxButton.OK, MessageBoxImage.Error);
            else
            {
                try
                {
                    var rows = dt.Select();

                    if (rows.Length == 1)
                    {
                        result = new Request(rows[0]["requestID"].ToString(), rows[0]["title"].ToString(), rows[0]["description"].ToString(), DateTime.Parse(rows[0]["submitDate"].ToString()), rows[0]["priority"].ToString(), rows[0]["status"].ToString(), rows[0]["degreeRequirement"].ToString(), searchCode, rows[0]["requesterEmail"].ToString());
                    }
                    else
                        throw new ArgumentException("Cannot find a request using '" + searchCode + "'");

                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show(ex.Message, "Search failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            return result;
        }

        // return the searched request info if it exists
        public static Request GetSearchedRequest(string searchCode)
        {
            Request result = null;
            DataTable dt = MySQL.selectQuery("select * from Request where searchCode='" + searchCode + "'");

            if (dt == null)
                Console.WriteLine("Search code not found");
            else
            {
                try
                {
                    var rows = dt.Select();

                    if (rows.Length == 1)
                    {
                        Console.WriteLine("Search code found, returning the info");
                        result = new Request(rows[0]["requestID"].ToString(), rows[0]["title"].ToString(), rows[0]["description"].ToString(), DateTime.Parse(rows[0]["submitDate"].ToString()), rows[0]["priority"].ToString(), rows[0]["status"].ToString(), rows[0]["degreeRequirement"].ToString(), searchCode, rows[0]["requesterEmail"].ToString());
                        
                    }
                    else
                        throw new ArgumentException("Cannot find a request using '" + searchCode + "'");

                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return result;
        }
       

        public static Request GetRequestByID(string id)
        {
            DataTable dt = MySQL.selectQuery("select * from Request");
            var reqs = dt.Select(string.Format("requestID = {0}", id));
            if (reqs.Length == 1) return GetRequestFromRow(reqs[0]);
            return null;
        }

        public static void EditRequest(string id, string property, string value)
        {
            // PROBLEM: works but need to restart application
            string query = "update Request set " + property + " = '" + value + "'" + " where requestID = '" + id + "'";            
            MySQL.executeQuery(query);
        }


        public static Request GetRequestFromRow(DataRow row)
        {
            return new Request(row["requestID"].ToString(), row["title"].ToString(), row["description"].ToString(),
                    DateTime.Parse(row["submitDate"].ToString()), row["priority"].ToString(), row["status"].ToString(),
                    row["degreeRequirement"].ToString(), row["searchCode"].ToString(), row["requesterEmail"].ToString());
        }
    }
}
