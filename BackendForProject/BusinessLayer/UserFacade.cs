using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class UserFacade
    {
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>();

        public void Register(string email, string username, string password)
        {
            if (_users.ContainsKey(email))
            {
                throw new Exception($"Email {email} already exists");
            }
            if (_users.ContainsKey(username))
            {
                throw new Exception($"Username {username} already exists");
            }
            User u = new User(email, username, password);
            _users.Add(username, u);
        }

        internal void SignIn(string username, string password)
        {
            if (_users.TryGetValue(username, out User user)) 
            { 
                if (user.Password == password)
                {
                    user.isLoggedIn = true;
                }
            }
            else
            {
                throw new Exception("Incorrect Username or Password");
            }
        }

        internal void SignOut(string username)
        {
            if (_users.TryGetValue(username, out User user))
            {
                if (user.isLoggedIn)
                {
                    user.isLoggedIn = false;
                }
            }
            else
            {
                throw new Exception("You are not signed in");
            }
        }
    }
}
