using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAO
{
    internal class UserDAO
    {
        private string email;
        private string password;
        internal string Email 
        {
            get => email;
            set {
                email = value;
                if(isPersistent) 
                    UserController.Update(email, UserEmailColumnName, email);
            }
        }

        internal string Password
        {
            get => password;
            set
            {
                password = value;
                if (isPersistent)
                    UserController.Update(email, UserPasswordColumnName, password);
            }
        }
        internal UserController UserController { get; set; }
        internal string UserEmailColumnName = "email";
        internal string UserPasswordColumnName = "password";
        private bool isPersistent = false;
        internal UserDAO(string email, string password) 
        {
            Email = email;
            Password = password;
            UserController = new UserController();
        }

        internal void persist()
        {
            UserController.Insert(this);
            isPersistent = true;
        }
    }
}
