using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAO
{
    public class UserDAO
    {
        private string email;
        private string password;
        public string Email 
        {
            get => email;
            set {
                email = value;
                if(isPersistent) 
                    UserController.Update(email, UserEmailColumnName, email);
            }
        }

        public string Password
        {
            get => password;
            set
            {
                password = value;
                if (isPersistent)
                    UserController.Update(email, UserPasswordColumnName, password);
            }
        }
        public UserController UserController { get; set; }
        public string UserEmailColumnName = "email";
        public string UserPasswordColumnName = "password";
        private bool isPersistent = false;
        public UserDAO(string email, string password) 
        {
            Email = email;
            Password = password;
            UserController = new UserController();
        }

        public void persist()
        {
            UserController.Insert(this);
            isPersistent = true;
        }
    }
}
