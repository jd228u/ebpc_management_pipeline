using ebpc_management_pipeline.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
using System.Windows.Shapes;

namespace ebpc_management_pipeline
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = new ViewModels.LoginViewModel();

        }

        private void PasswordTB_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext != null)
                ((ViewModels.LoginViewModel)DataContext).SecurePassword = ((PasswordBox)sender).SecurePassword;
        }

        private void adminlogin_Click(object sender, RoutedEventArgs e)
        {
            EmailTB.Text = "email@ebpc.com";
            PasswordTB.Password = "password";
        }
    }
}
