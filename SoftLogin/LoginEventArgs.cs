using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftLogin
{
    public class LoginEventArgs : EventArgs
    {
        public User LastUser
        {
            get;
            internal set;
        }
        public User CurrentUser
        {
            get;
            internal set;
        }

        public LoginEventArgs(User lastUser, User currentUser)
        {
            LastUser = lastUser;
            CurrentUser = currentUser;
        }   
    }
}
