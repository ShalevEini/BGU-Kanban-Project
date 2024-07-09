using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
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
        internal UserDAO userDAO;
        private string password;
        internal string email;
        internal bool IsLoggedIn;

        private const int MinPasswordLength = 6;
        private const int MaxPasswordLength = 20;
        private const string RegexForPassword = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$";

        internal UserBL(string email, string password)
        {
            userDAO = new UserDAO(null, null);
            this.Password = password;
            this.Email = email;
            this.IsLoggedIn = true;
            userDAO.persist();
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
                userDAO.Email = value;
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
                if (value.Length <= MinPasswordLength || value.Length >= MaxPasswordLength)
                {
                    throw new ArgumentException("Password must be between 6-20 characters");
                }
                if (!Regex.IsMatch(value, RegexForPassword))
                {
                    throw new ArgumentException("Password must include at least one uppercase letter, one lowercase character, and a number");
                }
                password = value;
                userDAO.Password = value;
            }
        }
    }
}
