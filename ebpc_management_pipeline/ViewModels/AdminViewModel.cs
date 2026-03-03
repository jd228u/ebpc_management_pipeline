using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using ebpc_management_pipeline.Models;
using ebpc_management_pipeline.ViewModels;

namespace ebpc_management_pipeline.ViewModels
{
    class AdminViewModel : Page
    {
        public AdminViewModel()
        {
            Title = "Admin";
            InitialiseViewModels();
        }

        //should probs move to different file
        public class EditCollectionsViewModel<T> : Page
        {
            public EditCollectionsViewModel(Action<object> edit, Action<object> add, Action<object> remove, Action<object> refresh)
            {
                CollectionView = CollectionViewSource.GetDefaultView(Objs);
                EditCommand = new UIHelpers.RelayCommand(edit);
                AddCommand = new UIHelpers.RelayCommand(add);
                RemoveCommand = new UIHelpers.RelayCommand(remove);
                RefreshCommand = new UIHelpers.RelayCommand(refresh);
            }

            public ICollectionView CollectionView { get; private set; }

            public ObservableCollection<T> Objs { get; private set; } = new ObservableCollection<T>();

            public ICommand EditCommand { get; set; }
            public ICommand RemoveCommand { get; set; }
            public ICommand AddCommand { get; set; }
            public ICommand RefreshCommand { get; set; }
        }

        public EditCollectionsViewModel<Models.User> UsersViewModel { get; private set; }
        public EditCollectionsViewModel<string> CategoriesViewModel { get; private set; }
        public EditCollectionsViewModel<Models.ProjectManager> ProjManagersViewModel { get; private set; }
        public EditCollectionsViewModel<Models.EmailTemplate> EmailTemplateViewModel { get; private set; }

        private void InitialiseViewModels()
        {
            UsersViewModel = new EditCollectionsViewModel<Models.User>(EditUser, AddUser, RemoveUser, RefreshUsers);
            UsersViewModel.RefreshCommand.Execute(null);

            CategoriesViewModel = new EditCollectionsViewModel<string>(EditCategory, AddCategory, RemoveCategory, RefreshCategories);
            CategoriesViewModel.RefreshCommand.Execute(null);

            ProjManagersViewModel = new EditCollectionsViewModel<Models.ProjectManager>(EditProjManagers, AddProjManagers, RemoveProjManagers, RefreshProjManagers);
            ProjManagersViewModel.RefreshCommand.Execute(null);

            EmailTemplateViewModel = new EditCollectionsViewModel<Models.EmailTemplate>(EditTemplate, AddTemplate, RemoveTemplate, RefreshTemplates);
            EmailTemplateViewModel.RefreshCommand.Execute(null);
        }

        #region Users

        private User selectedUser;
        public User SelectedUser
        {
            get { return selectedUser; }
            set
            {
                selectedUser = value;
                OnPropertyChanged("SelectedUser");
            }
        }
        private void UsersViewModel_CurrentChanged(object sender, EventArgs e)
        {
            if (UsersViewModel.CollectionView.CurrentItem is User)
            {
                SelectedUser = (User)UsersViewModel.CollectionView.CurrentItem;
            }
        }
        /// <summary>
        /// reloads the UserViewModel with entries from the database 
        /// </summary>
        /// <param name="param"></param>
        private void RefreshUsers(object param)
        {
            UsersViewModel.Objs.Clear();
            foreach (Models.User account in GetUsers())
                UsersViewModel.Objs.Add(account);
        }
        public static IEnumerable<Models.User> GetUsers()
        {
            DataTable dt = MySQL.selectQuery("select * from User");

            foreach (DataRow row in dt.Rows)
                yield return GetUserFromRow(row);
        }
        private static Models.User GetUserFromRow(DataRow row)
        {
            return new Models.User(row["email"].ToString(), row["firstname"].ToString(),
                row["lastname"].ToString(), row["password"].ToString(), row["permissiontype"].ToString());
        }

        /// <summary>
        /// get the user from the current item of UserViewModel and change it's properties
        /// </summary>
        /// <param name="parameter"></param>
        private void EditUser(object parameter)
        {
            //get the new user properties - incorrect
            Models.User param = (Models.User)parameter;

            String query = "";

            //search for user
            foreach (Models.User account in GetUsers())
            {
                // if the user is found then update it's properties
                if (selectedUser.Email == account.Email)
                {
                    //update the database entry for the currently selected user
                    query = "update User set email = '" + param.Email + "', " + "firstname = '" + param.Firstname + "', "
                                + "lastname = '" + param.Lastname + "', " + "password = '" + param.Password + "', "
                                + "permissiontype = '" + param.PermissionType + "' " + "where email = '" + selectedUser.Email + "'";
                    MySQL.executeQuery(query);
                }
                else
                {
                    Console.WriteLine("User not found.");
                }
            }

            //refresh the UserViewModel
            RefreshUsers(param);

            Console.WriteLine("You clicked EditUser");
        }

        /// <summary>
        /// get user from current item in UsersViewModel then remove from database and refresh
        /// </summary>
        /// <param name="param"></param>
        private void RemoveUser(object param)
        {
            String query = "";

            //get the user from the current item of UserViewModel
            foreach (Models.User account in GetUsers())
            {
                if (selectedUser != null)
                {
                    if (selectedUser.Equals(account))
                    {
                        //remove from database
                        query = "delete from User where email = '" + selectedUser.Email.ToString() + "'";
                        MySQL.executeQuery(query);
                    }
                }
            }

            //refresh the UserViewModel
            RefreshUsers(param);

            Console.WriteLine("You clicked RemoveUser");
        }

        /// <summary>
        /// add user to database and update UserViewModel
        /// </summary>
        /// <param name="parameter"></param>
        private void AddUser(object parameter)
        {
            Models.User param = (Models.User)parameter;
            String query = "";

            //add user to the database
            query = "insert into User (email, firstname, lastname, password, permissiontype) " +
                       "values('" + param.Email + "', '" + param.Firstname + "', '" + param.Lastname + "', '" +
                       param.Password + "', '" + param.PermissionType + "');";

            MySQL.executeQuery(query);

            //reload the UserViewModel
            RefreshUsers(param);

            Console.WriteLine("You clicked AddUser");
        }

        #endregion

        #region Categories
        /// <summary>
        /// open category form and add to database and refresh categories
        /// </summary>
        /// <param name="param"></param>
        private void AddCategory(object param)
        {
            String query = "";
            query = "insert into Category (categoryName) " + "values('" + param.ToString() + "');";
            MySQL.executeQuery(query);

            Console.WriteLine("You've added " + param.ToString() + " to Categories.");
        }

        /// <summary>
        /// get current item from CategoriesViewModel.CollectionView and open form
        /// </summary>
        /// <param name="param"></param>
        private void EditCategory(object param)
        {
            //get current item from CategoriesViewModel.CollectionView
            object currentlySelected = CategoriesViewModel.CollectionView.CurrentItem;

            String query = "";
            query = "update Category set categoryName = '" + param.ToString() + "'" +
                " where categoryName = '" + currentlySelected.ToString() + "'";
            MySQL.executeQuery(query);

            Console.WriteLine("You clicked EditCategory");
        }

        /// <summary>
        /// get current item from CategoriesViewModel.CollectionView and remove from database and refresh
        /// </summary>
        /// <param name="param"></param>
        private void RemoveCategory(object param)
        {
            //get current item from CategoriesViewModel.CollectionView
            object currentlySelected = CategoriesViewModel.CollectionView.CurrentItem;

            //remove from database
            String query = "";
            query = "delete from Category where categoryName = '" + currentlySelected.ToString() + "'";
            MySQL.executeQuery(query);

            //reload CategoriesViewModel
            RefreshCategories(param);

            Console.WriteLine("You clicked RemoveCategory");

        }

        /// <summary>
        /// get category and add to CategoriesViewModel.Objs
        /// </summary>
        /// <param name="param"></param>
        private void RefreshCategories(object param)
        {
            CategoriesViewModel.Objs.Clear();

            foreach (String category in GetCategories())
                CategoriesViewModel.Objs.Add(category);
        }

        public static IEnumerable<String> GetCategories()
        {
            DataTable dt = MySQL.selectQuery("select * from Category");

            foreach (DataRow row in dt.Rows)
                yield return row["categoryName"].ToString();
        }


        #endregion

        #region Project Managers

        /// <summary>
        /// get project managers from database and add use to reload ProjManagersViewModel
        /// </summary>
        /// <param name="param"></param>
        private void RefreshProjManagers(object param)
        {
            //reload project manager view model
            ProjManagersViewModel.Objs.Clear();
            foreach (Models.ProjectManager account in GetManagers())
                ProjManagersViewModel.Objs.Add(account);

            //default Manager accounts
            ProjManagersViewModel.Objs.Add(new Models.ProjectManager("proj1", "last1", "proj1@ebpc.com", "12345678"));
            ProjManagersViewModel.Objs.Add(new Models.ProjectManager("proj2", "last2", "proj2@ebpc.com", "02468024"));
            ProjManagersViewModel.Objs.Add(new Models.ProjectManager("proj3", "last3", "proj3@ebpc.com", "13579135"));
        }
        public static IEnumerable<Models.ProjectManager> GetManagers()
        {
            DataTable dt = MySQL.selectQuery("select * from ProjectManager");

            foreach (DataRow row in dt.Rows)
                yield return GetManagerFromRow(row);
        }
        private static Models.ProjectManager GetManagerFromRow(DataRow row)
        {
            return new Models.ProjectManager(row["email"].ToString(), row["firstname"].ToString(),
                row["lastname"].ToString(), row["phoneNum"].ToString());
        }

        /// <summary>
        /// get project manager from current item of ProjManagersViewModel.CollectionView and change it  
        /// using the object passed into this method
        /// </summary>
        /// <param name="parameter"></param>
        private void EditProjManagers(object parameter)
        {
            //get project manager from current item of ProjManagersViewModel.CollectionView 
            Models.ProjectManager currentlySelected = (Models.ProjectManager)ProjManagersViewModel.CollectionView.CurrentItem;
            //get the new manager properties
            Models.ProjectManager param = (Models.ProjectManager)parameter;

            String query = "";

            //search for manager
            foreach (Models.ProjectManager account in GetManagers())
            {
                // when the manager is found, update it's properties
                if (currentlySelected.Email == account.Email)
                {
                    //update the database entry for the currently selected manager
                    query = "update ProjectManager set email = '" + param.Email + "', " + "firstname = '" + param.FirstName + "', "
                                + "lastname = '" + param.LastName + "', " + "phoneNum = '" + param.PhoneNumber + "' "
                                + "where email = '" + currentlySelected.Email + "'";

                    MySQL.executeQuery(query);
                }
                else
                {
                    Console.WriteLine("manager not found.");
                }
            }

            //refresh the manager view model
            RefreshProjManagers(param);

            Console.WriteLine("You clicked EditProjManagers");
        }

        /// <summary>
        /// get project manager from current item of ProjManagersViewModel.CollectionView and remove 
        /// from database and refresh
        /// </summary>
        /// <param name="param"></param>
        private void RemoveProjManagers(object param)
        {

            //get project manager from current item of ProjManagersViewModel.CollectionView 
            Models.ProjectManager currentlySelected = (Models.ProjectManager)ProjManagersViewModel.CollectionView.CurrentItem;

            //remove from database
            String query = "";
            query = "delete from ProjectManager where email = '" + currentlySelected.Email + "'";
            MySQL.executeQuery(query);

            //and refresh
            RefreshProjManagers(param);

            Console.WriteLine("You clicked RemoveProjManagers");
        }

        /// <summary>
        /// open form to add project manager and then update database and refresh the view model
        /// </summary>
        /// <param name="parameter"></param>
        private void AddProjManagers(object parameter)
        {

            //get the new project manager
            Models.ProjectManager param = (Models.ProjectManager)parameter;

            //add project manager into to the database
            String query = "insert into ProjectManager (email, firstname, lastname, phoneNum) " +
                            "values('" + param.Email + "', '" + param.FirstName + "', '"
                            + param.LastName + "', '" + param.PhoneNumber + "');";

            MySQL.executeQuery(query);

            //reload the project manager view model
            RefreshProjManagers(param);

            Console.WriteLine("You clicked AddProjManagers");
        }
        #endregion

        #region email templates

        /// <summary>
        /// add new template to database and refesh view model
        /// </summary>
        /// <param name="parameter"></param>
        private void AddTemplate(object parameter)
        {
            //get the new template
            Models.EmailTemplate param = (Models.EmailTemplate)parameter;

            //add new template into to the database
            String query = "insert into Template (templateType, subject, messageBody) " +
                            "values('" + param.Type + "', '" + param.Subject + "', '"
                            + param.Message + "');";

            MySQL.executeQuery(query);

            //reload TemplateViewModel
            RefreshTemplates(param);

            Console.WriteLine("You've added a new template.");
        }

        /// <summary>
        /// get current item from EmailTemplateViewModel.CollectionView and change it using the parameter
        /// </summary>
        /// <param name="param"></param>
        private void EditTemplate(object parameter)
        {
            //get current item from EmailTemplateViewModel.CollectionView
            Models.EmailTemplate currentlySelected = (Models.EmailTemplate)EmailTemplateViewModel.CollectionView.CurrentItem;

            //get the new template property values
            Models.EmailTemplate param = (Models.EmailTemplate)parameter;

            String query = "";

            //search for template only if new template type value is accept or reject
            if (param.Type == "accept" || param.Type == "reject")
            {
                foreach (Models.EmailTemplate template in GetTemplates())
                {
                    // when the template is found, update it's properties
                    if (currentlySelected == template)
                    {
                        //update the database entry for the currently selected template
                        query = "update Template set templateType = '" + param.Type + "', " + "subject = '"
                            + param.Subject + "', " + "messageBody = '" + param.Message + "'";

                        MySQL.executeQuery(query);
                    }
                }
            }
            else
            {
                Console.WriteLine("A template must have a type of either accept or reject.");
            }

            //reload TemplateViewModel
            RefreshTemplates(param);

            Console.WriteLine("You clicked Edit Template");
        }

        /// <summary>
        /// remove template from database and refresh view model
        /// </summary>
        /// <param name="param"></param>
        private void RemoveTemplate(object param)
        {
            //get current item from EmailTemplateViewModel.CollectionView
            Models.EmailTemplate currentlySelected = (Models.EmailTemplate)EmailTemplateViewModel.CollectionView.CurrentItem;

            //remove from database
            String query = "";
            query = "delete from Template where templateType = '" + currentlySelected.Type + "'";
            MySQL.executeQuery(query);

            //reload TemplateViewModel
            RefreshTemplates(param);

            Console.WriteLine("You clicked Remove Template");

        }

        /// <summary>
        /// reload the email templates into the template view from the database
        /// </summary>
        /// <param name="param"></param>
        private void RefreshTemplates(object param)
        {
            EmailTemplateViewModel.Objs.Clear();

            foreach (Models.EmailTemplate template in GetTemplates())
                EmailTemplateViewModel.Objs.Add(template);
        }

        public static IEnumerable<Models.EmailTemplate> GetTemplates()
        {
            DataTable dt = MySQL.selectQuery("select * from Template");

            foreach (DataRow row in dt.Rows)
            {
                yield return GetTemplateFromRow(row);
            }

        }
        private static Models.EmailTemplate GetTemplateFromRow(DataRow row)
        {
            return new Models.EmailTemplate(row["templateType"].ToString(), row["subject"].ToString(),
             row["messageBody"].ToString());
        }


        #endregion

    }
}
