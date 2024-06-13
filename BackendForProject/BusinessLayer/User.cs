using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    public class User
    {
        private string password;
        internal string email;
        internal string username;
        internal bool isLoggedIn;
        internal string Email
        {
            get => email;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                email = value;
            }
        }

        internal string Username 
        {
            get => username;
            set{
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                username = value;
            }
        }

        internal string Password
        {
            get => password;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }
                password = value;
            }
        }

        internal User(string password, string email, string username)
        {
            this.Password = password;
            this.Email = email;
            this.Username = username;
        }

    }
}
