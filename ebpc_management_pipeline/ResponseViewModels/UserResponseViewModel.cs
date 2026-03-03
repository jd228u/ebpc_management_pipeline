using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ebpc_management_pipeline.ResponseViewModels
{
    public enum UserResponseOption { EditUser, AddUser}
    class UserResponseViewModel : UserResponse
    {
        public UserResponseViewModel(UserResponseOption option, Models.User user) : base(user)
        {
            switch (option)
            {
                case UserResponseOption.AddUser:
                    Page = new UserAdd(user);
                    break;
                case UserResponseOption.EditUser:
                    Page = new UserEdit(user);
                    break;
                default:
                    Console.WriteLine("No page to display yet");
                    break;
            }

            User = user;
            if (Page != null) Page.userClose += (s, e) => OnUserClose();
        }

        public UserResponse Page { get; private set; }

        public Models.User User { get; private set; }
    }
}
