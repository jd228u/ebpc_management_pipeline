using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace ebpc_management_pipeline.ViewModels
{
    class ActivityLogViewModel : Page
    {
        //add activities to this, not ActivitiesView
        private static ObservableCollection<Models.Activity> activities = new ObservableCollection<Models.Activity>();

        public ActivityLogViewModel()
        {
            Title = "Activity Log";
            LoadData();
            ActivitiesView = CollectionViewSource.GetDefaultView(activities);
        }

        public Models.Request Request { get; private set; }

        public string SearchTerm { get; set; }

        public ICommand SearchCommand => new UIHelpers.RelayCommand(Search);        

        public static ICollectionView ActivitiesView { get; private set; }

        private static void LoadData()
        {
            DataTable dt = new DataTable();
            dt = MySQL.selectQuery("select description, date from Activity UNION ALL select description, date from ActivityRequester ORDER BY date DESC");
            // !!
            // temporary work around for null exceptions being triggered
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    activities.Add(new Models.Activity(row["description"].ToString(), row["date"].ToString()));
                }
            }
        }

        public static void Refresh()
        {
            activities.Clear();
            LoadData();
            ActivitiesView = CollectionViewSource.GetDefaultView(activities);
        }

        private void Search(object param = null)
        {
            try
            {
                Predicate<object> search = new Predicate<object>(a => ((Models.Activity)a).Description.Contains(SearchTerm));
                ActivitiesView.Filter = search;
                ActivitiesView.Refresh();

                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    //Log activity
                    new Models.Activity("", "search", LoggedInUser.Email, SearchTerm, "Activity log");
                    Refresh();
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Error in ActivityLogViewModel: " + e.Message);
            }            
        }
    }
}
