using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.Models
{
    class User
    {
        private List<string> loggedInUser = new List<string>();
        public string Email { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Password { get; set; }
        public string PermissionType { get; set; }

        //public void addUser(User user) { loggedInUser.Add(user);  }

        public User(String _email, String _firstName, String _lastName, String _password, String _permissionType)
        {
            Email = _email;
            Firstname = _firstName;
            Lastname = _lastName;
            Password = _password;
            PermissionType = _permissionType;
        }

    }
}
