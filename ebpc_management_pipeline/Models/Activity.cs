using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.Models
{
    class Activity
    {
        /// <summary>
        /// Logs an activity.
        /// </summary>
        /// <param name="type">The type of user who committed the activity (Triage, Admin, Requester)</param>
        /// <param name="user">The user who committed the activity</param>
        /// <param name="category">The type of activity</param>
        /// <param name="item1">Primary item of the activity</param>
        /// <param name="item2">Secondary item of the activity</param>
        public Activity(string type, string category, string user, string item1, string item2)
        {
            //Set description
            string description = "";
            switch (category)
            {
                case "submit":
                    description = user + " submitted " + item1;
                    break;
                case "editRequest":
                    description = user + " edited " + item1;
                    break;
                case "cancelRequest":
                    description = user + " cancelled " + item1;
                    break;
                case "accept":
                    description = user + " accepted " + item1 + " assigned to " + item2;
                    break;
                case "reject":
                    description = user + " rejected " + item1;
                    break;
                case "addnote":
                    description = user + " added note " + item1 + " to " + item2;
                    break;
                case "requestinfo":
                    description = user + " requested more information for " + item1 + " for " + item2;
                    break;
                case "sendinfo":
                    description = user + " sent more information for " + item1;
                    break;
                case "search":
                    description = user + " searched \"" + item1 + "\" in " + item2;
                    break;
                case "exportpage":
                    description = user + " exported the Statistics and Reports page";
                    break;
                case "addUser": case "addCategory": case "addTemplate": case "addManager":
                    description = user + " added " + item1;
                    break;
                case "editUser": case "editCategory": case "editTemplate": case "editManager":
                    description = user + " edited " + item1;
                    break;
                case "deleteUser": case "deleteCategory": case "deleteTemplate": case "deleteManager":
                    description = user + " deleted " + item1;
                    break;
            }

            // Set date
            DateTime date = DateTime.Now;

            // Insert into table
            string query = "";
            if (type != "Requester")
            {
                query = string.Format("Insert into Activity (category, description, date, user, primaryItem, secondaryItem) values ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}')", category, description, date.ToString("yyyy-MM-dd HH:mm:ss.fff"), user, item1, item2);
            }
            else
            {
                query = string.Format("Insert into ActivityRequester (category, description, date, user) values ('{0}', '{1}', '{2}', '{3}')", category, description, date.ToString("yyyy-MM-dd HH:mm:ss.fff"), user);
            }

            MySQL.executeQuery(query);
        }

        public Activity(string desc, string date)
        {
            Description = desc;
            Date = DateTime.ParseExact(date, "d/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture);
        }

        public string Description { get; }
        public DateTime Date { get; }
    }
}
