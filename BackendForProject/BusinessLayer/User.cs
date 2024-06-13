using System;
using System.Text.RegularExpressions;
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

        internal User(string email, string username, string password)
        {
            this.Password = password;
            this.Email = email;
            this.Username = username;
            this.IsLoggedIn = true;
        }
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
                    throw new ArgumentNullException("password is null");
                }
                if (value.Length < 6 || value.Length > 20)
                {
                    throw new ArgumentException("password must be between 6-20 characters");
                }
                if (!Regex.IsMatch(value, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$")){
                    throw new ArgumentException("password must include at least one uppercase letter, one lowercase character, and a number");
                }
                password = value;
            }
        }

        internal bool IsLoggedIn
        {
            get => isLoggedIn;
            set
            {
                isLoggedIn = value;
            }
        }
    }
}
