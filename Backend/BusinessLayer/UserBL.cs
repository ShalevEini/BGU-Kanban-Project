using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserBL
    {
        private string password;
        internal string email;
        internal bool IsLoggedIn;

        internal UserBL(string email, string password)
        {
            this.Password = password;
            this.Email = email;
            this.IsLoggedIn = true;
        }
        internal string Email
        {
            get => email;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException();
                }
                if (value == "")
                {
                    throw new Exception("Please insert an email");
                }
                email = value;
            }
        }
        internal string Password
        {
            get => password;
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException();
                }
                if (value.Length < 6 || value.Length > 20)
                {
                    throw new ArgumentException("Password must be between 6-20 characters");
                }
                if (!Regex.IsMatch(value, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$"))
                {
                    throw new ArgumentException("Password must include at least one uppercase letter, one lowercase character, and a number");
                }
                password = value;
            }
        }
    }
}
