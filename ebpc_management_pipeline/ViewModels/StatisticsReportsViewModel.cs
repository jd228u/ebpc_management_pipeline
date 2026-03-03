using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ViewModels
{
    class StatisticsReportsViewModel : Page
    {
        // requests received
        private int reqRec_7days;
        private int reqRec_currentmonth;
        private int reqRec_30days;
        private int reqRec_365days;
        // outcomes
        private int outcome_acceptedassigned;
        private int outcome_reqforinfo;
        private int outcome_rejected;
        // timing
        private string timing_avgresponse;
        private string timing_inforesponse;
        private string timing_avgassignment;
        // frequent themes
        private string[] freq_requestTypes;
        private string[] freq_infoRequestedTypes;
        private string[] freq_rejectionReason;

        double avgAcceptance;
        
        public StatisticsReportsViewModel()
        {
            Title = "Statistics and reports";
            reqRec_7days = GetReqRec_7days();
            reqRec_currentmonth = GetReqRec_currentmonth();
            reqRec_30days = GetReqRec_30days();
            reqRec_365days = GetReqRec_365days();

            outcome_acceptedassigned = GetOutcome_acceptedassigned();
            outcome_reqforinfo = GetOutcome_reqforinfo();
            outcome_rejected = GetOutcome_rejected();

            timing_avgresponse = GetTiming_avgresponse();
            timing_inforesponse = GetTiming_inforesponse();
            timing_avgassignment = GetTiming_avgassignment();

            freq_requestTypes = Getfreq_requestTypes();
            freq_infoRequestedTypes = Getfreq_infoRequestedTypes();
            freq_rejectionReason = Getfreq_rejectionReason();
        }
        
        /// Get the most frequent rejection types
        private string[] Getfreq_rejectionReason()
        {
            DataTable dt = MySQL.selectQuery("select reason, count(*) from RejectedRequest group by reason order by count(*) desc");
            string[] rejections = { dt.Rows[0][0].ToString(), dt.Rows[1][0].ToString(), dt.Rows[2][0].ToString() };
            return rejections;
        }

        /// Get the most frequent categories for more info requested
        private string[] Getfreq_infoRequestedTypes()
        {
            DataTable dt = MySQL.selectQuery("select infoCategory, count(*) from MoreInfoRequired group by infoCategory order by count(*) desc");
            string[] inforequests = { dt.Rows[0][0].ToString(), dt.Rows[1][0].ToString(), dt.Rows[2][0].ToString() };     
            return inforequests;
        }

        ///  Get the most frequent request types
        private string[] Getfreq_requestTypes()
        {
            DataTable dt = MySQL.selectQuery("select categoryName, count(categoryName) as count from RequestHasCategory group by categoryName order by count DESC");
            string[] requestTypes = { dt.Rows[0][0].ToString(), dt.Rows[1][0].ToString(), dt.Rows[2][0].ToString() };
            return requestTypes;
        }

        ///  Gets the average time from submission to accepted and assigned
        private string GetTiming_avgassignment()
        {
            DataTable dt = MySQL.selectQuery("select avg(TIME_TO_SEC(TIMEDIFF(a.date, r.submitDate))) from Request r inner join (select requestID, date from AcceptedRequest) a where r.requestID = a.requestID");
            avgAcceptance = Math.Round(double.Parse(dt.Rows[0][0].ToString()), 0);

            TimeSpan time = TimeSpan.FromSeconds(avgAcceptance);
            string avg = time.Hours + "h " + time.Minutes + "m";
            return avg;
        }

        ///  Gets the average time to receive a response after a request for more information is made
        private string GetTiming_inforesponse()
        {
            DataTable dt = MySQL.selectQuery("select avg(TIME_TO_SEC(TIMEDIFF(dateProvided, date))) from MoreInfoRequired where dateProvided IS NOT NULL");
            double seconds = Math.Round(double.Parse(dt.Rows[0][0].ToString()), 0);
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            string avg = time.Hours + "h " + time.Minutes + "m";
            return avg;
        }

        ///  Gets the average time for triage to respond to pending requests (submission to status change)
        private string GetTiming_avgresponse()
        {
            DataTable dt = new DataTable();

            //Average to rejection
            dt = MySQL.selectQuery("select avg(TIME_TO_SEC(TIMEDIFF(a.date, r.submitDate))) from Request r inner join (select requestID, date from RejectedRequest) a where r.requestID = a.requestID");
            double secondsReject = Math.Round(double.Parse(dt.Rows[0][0].ToString()), 0);

            //Average to request more info
            dt = MySQL.selectQuery("select avg(TIME_TO_SEC(TIMEDIFF(a.date, r.submitDate))) from Request r inner join (select requestID, date from MoreInfoRequired) a where r.requestID = a.requestID");
            double secondsInfo = Math.Round(double.Parse(dt.Rows[0][0].ToString()), 0);

            //Get average of all responses
            double seconds = (avgAcceptance + secondsReject + secondsInfo) / 3;
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            string avg = time.Hours + "h " + time.Minutes + "m";
            return avg;
        }

        ///  Gets the total number of requests that were rejected
        private int GetOutcome_rejected()
        {
            DataTable dt = MySQL.selectQuery("select count(*) from Request where status = 'rejected'");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        ///  Gets the total number of requests for information (to requestors)
        private int GetOutcome_reqforinfo()
        {
            DataTable dt = MySQL.selectQuery("select count(*) from AdditionalInfo");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// Gets the total number of requests that have been accepted and assigned
        private int GetOutcome_acceptedassigned()
        {
            DataTable dt = MySQL.selectQuery("select count(*) from Request where status = 'accepted'");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// Gets the number of requests received in the last 7 days
        private int GetReqRec_7days()
        {
            DataTable dt = MySQL.selectQuery("SELECT COUNT(*) FROM Request WHERE submitDate >= DATE(NOW() - INTERVAL 7 DAY)");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// Gets the number of requests received for the current month
        private int GetReqRec_currentmonth()
        {
            DataTable dt = MySQL.selectQuery("select count(*) from Request where month(submitDate) = month(CURRENT_DATE())");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// Gets the number of requests received in the last 30 days
        private int GetReqRec_30days()
        {
            DataTable dt = MySQL.selectQuery("SELECT COUNT(*) FROM Request WHERE submitDate >= DATE(NOW() - INTERVAL 30 DAY)");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        /// Gets the number of requests received in the last 365 days
        private int GetReqRec_365days()
        {
            DataTable dt = MySQL.selectQuery("select count(*) from Request where year(submitDate) = year(CURRENT_DATE())");
            return Convert.ToInt32(dt.Rows[0][0]);
        }

        // GETTERS & SETTERS

        public int ReqRec_7days
        {
            get { return reqRec_7days; }
            set { reqRec_7days = value; }
        }

        public int ReqRec_currentmonth
        {
            get { return reqRec_currentmonth; }
            set { reqRec_currentmonth = value; }
        }

        public int ReqRec_30days
        {
            get { return reqRec_30days; }
            set { reqRec_30days = value; }
        }

        public int ReqRec_365days
        {
            get { return reqRec_365days; }
            set { reqRec_365days = value; }
        }
        
        public int Outcome_acceptedassigned
        {
            get { return outcome_acceptedassigned; }
            set { outcome_acceptedassigned = value; }
        }

        public int Outcome_reqforinfo
        {
            get { return outcome_reqforinfo; }
            set { outcome_reqforinfo = value; }
        }

        public int Outcome_rejected
        {
            get { return outcome_rejected; }
            set { outcome_rejected = value; }
        }

        public string Timing_avgresponse
        {
            get { return timing_avgresponse; }
            set { timing_avgresponse = value; }
        }

        public string Timing_inforesponse
        {
            get { return timing_inforesponse; }
            set { timing_inforesponse = value; }
        }

        public string Timing_avgassignment
        {
            get { return timing_avgassignment; }
            set { timing_avgassignment = value; }
        }

        public string[] Freq_requestTypes
        {
            get { return freq_requestTypes; }
            set { freq_requestTypes = value; }
        }

        public string[] Freq_infoRequestedTypes
        {
            get { return freq_infoRequestedTypes; }
            set { freq_infoRequestedTypes = value; }
        }

        public string[] Freq_rejectionReason
        {
            get { return freq_rejectionReason; }
            set { freq_rejectionReason = value; }
        }

    }
}