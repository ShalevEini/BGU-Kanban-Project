using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.BusinessLayer
{
    internal class UserFacade
    {
        private readonly Dictionary<string, UserBL> _users = new Dictionary<string, UserBL>();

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
            UserBL u = new UserBL(email, username, password);
            _users.Add(username, u);
        }

        internal void SignIn(string username, string password)
        {
            if (_users.TryGetValue(username, out UserBL user)) 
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
            if (_users.TryGetValue(username, out UserBL user))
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
