using ebpc_management_pipeline.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ebpc_management_pipeline.Views
{
    /// <summary>
    /// Interaction logic for StatisticsReportsView.xaml
    /// </summary>
    public partial class StatisticsReportsView : UserControl
    {
        public StatisticsReportsView()
        {
            InitializeComponent();
        }

        // method to print the stats and reports page
        private void Print_Click(object sender, RoutedEventArgs e)
        {
            try
            {        
                PrintDialog dialog = new PrintDialog();

                if (dialog.ShowDialog() != true)
                    return;
                // hide the printBtn
                printBtn.Visibility = Visibility.Hidden;
                dialog.PrintVisual(_mainFrame, "Print Statistics Report");
                // show the printBtn
                printBtn.Visibility = Visibility.Visible;

                //Log activity
                new Models.Activity("", "exportpage", LoggedInUser.Email, "", "");
                ActivityLogViewModel.Refresh();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Print Screen", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
