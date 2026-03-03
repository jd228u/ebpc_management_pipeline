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

namespace ebpc_management_pipeline.ResponseViewModels
{
    /// <summary>
    /// to be used by the edit user method in AdminViewModel to gain the new user information
    /// not complete
    /// </summary>
    class UserEdit : UserResponse
    {
        public User editUser;
        public UserEdit(Models.User _user) : base(_user)
        {
            editUser = _user;

        }
    }
}