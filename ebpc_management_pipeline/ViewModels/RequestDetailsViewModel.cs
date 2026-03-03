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
using Ubiety.Dns.Core;
using Request = ebpc_management_pipeline.Models.Request;
using System.Windows.Media;
using ebpc_management_pipeline.ResponseViewModels;
using ebpc_management_pipeline.Models;
using System.Windows.Data;
using System.Globalization;

namespace ebpc_management_pipeline.ViewModels
{
    class RequestDetailsViewModel
    {
        public RequestDetailsViewModel(RequestDetailsWindow window, Request request)
        {
            //Request
            Selected = request;

            //Degree
            DataTable dt = MySQL.selectQuery("select degreeRequirement from Request where requestID = '" + request.RequestID + "'");
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0][0].ToString() == "0")
                    DegreeRequirement = "Not required";
                else
                    DegreeRequirement = "Required";
            }

            //Categories
            dt = MySQL.selectQuery("select categoryName from RequestHasCategory where requestID = '" + request.RequestID + "'");
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Categories += dt.Rows[i][0].ToString();
                    if (i < dt.Rows.Count - 1)
                        Categories += ", ";
                }
            }

            //Additional Info
            ObservableCollection<AdditionalInfo> infos = new ObservableCollection<AdditionalInfo>();
            infos.Clear();
            dt = MySQL.selectQuery("select date, infoCategory, infoProvided from MoreInfoRequired where requestID ='" + request.RequestID + "'");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string info = row["infoProvided"].ToString();
                    if (string.IsNullOrEmpty(info))
                        info = "";
                    infos.Add(new AdditionalInfo(DateTime.ParseExact(row["date"].ToString(), "d/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture), row["infoCategory"].ToString(), info));
                }
            }
            AdditionalInfoView = CollectionViewSource.GetDefaultView(infos);

            //Duration
            int days = 0; int hours = 0;
            if (request.Status != "pending")
            {
                string table = "AcceptedRequest";
                if (request.Status == "rejected")
                    table = "RejectedRequest";

                dt = MySQL.selectQuery("select TIME_TO_SEC(TIMEDIFF(a.date, r.submitDate)) from Request r inner join (select requestID, date from " + table + ") a where r.requestID = a.requestID and r.requestID = '" + request.RequestID + "'");
                if (dt.Rows.Count > 0)
                {
                    double seconds = Math.Round(double.Parse(dt.Rows[0][0].ToString()), 0);
                    TimeSpan time = TimeSpan.FromSeconds(seconds);
                    days = time.Days; hours = time.Hours;
                }
            }
            else
            {
                days = request.Duration.Days; hours = request.Duration.Hours;
            }
            Duration = "since " + days + "d " + hours + "h ago";

            //Special Row
            if (request.Status == "pending")
            {
                Column = "Info requests";
                dt = MySQL.selectQuery("select count(*) from MoreInfoRequired where requestID = '" + request.RequestID + "'");
                if (dt.Rows.Count > 0)
                    Row = dt.Rows[0][0].ToString();
                else
                    Row = "0";
            }
            else if (request.Status == "accepted")
            {
                Column = "Assigned";
                dt = MySQL.selectQuery("select firstname, lastname from ProjectManager where email = (select projectManager from AcceptedRequest where requestID = '" + request.RequestID + "')");
                if (dt.Rows.Count > 0)
                    Row = dt.Rows[0][0].ToString() + " " + dt.Rows[0][1].ToString();
                else
                    Row = "Unassigned";
            }
            else
            {
                Column = "Reason";
                dt = MySQL.selectQuery("select reason from RejectedRequest where requestID = '" + request.RequestID + "'");
                if (dt.Rows.Count > 0)
                    Row = dt.Rows[0][0].ToString();
                else
                    Row = "Not provided";
            }

            //Note
            ObservableCollection<Note> notes = new ObservableCollection<Note>();
            notes.Clear();
            dt = MySQL.selectQuery("select * from Note where requestID = '" + request.RequestID + "'");
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    notes.Add(new Note(row["noteID"].ToString(), row["subject"].ToString(), row["body"].ToString(), row["date"].ToString(), row["requestID"].ToString(), row["user"].ToString()));
                }
            }
            NoteView = CollectionViewSource.GetDefaultView(notes);
        }

        public Request Selected { get; set; }
        public Note note { get; set; }
        public string DegreeRequirement { get; set; }
        public string Categories { get; set; }
        public string Duration { get; set; }
        public string Row { get; set; }
        public string Column { get; set; }
        public ICollectionView AdditionalInfoView { get; private set; }
        public ICollectionView NoteView { get; private set; }
    }
}
