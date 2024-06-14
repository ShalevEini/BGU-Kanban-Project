using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class UserFacade
    {
        private readonly Dictionary<string, UserBL> _users = new Dictionary<string, UserBL>();
        private readonly Dictionary<string, UserBL> _usersByEmail = new Dictionary<string, UserBL>();

        internal void Register(string email, string username, string password)
        {
            if (_users.ContainsKey(username))
            {
                throw new Exception($"Username {username} already exists");
            }
            else if (_usersByEmail.ContainsKey(email))
            {
                throw new Exception($"Email {email} already exists");
            }
            UserBL u = new UserBL(email, username, password);
            _users.Add(username, u);
            _usersByEmail.Add(email, u);
        }

        internal void SignIn(string username, string password)
        {
            if (_users.TryGetValue(username, out UserBL user)) 
            { 
                if (user.Password == password)
                {
                    user.IsLoggedIn = true;
                }
            }
        }

        internal void SignOut(string username)
        {
            if (_users.TryGetValue(username, out UserBL user))
            {
                if (user.IsLoggedIn)
                {
                    user.IsLoggedIn = false;
                }
            }
        }

        internal void ChangePassword(string username, string yourPassword, string newPassword)
        {
            if (_users.TryGetValue(username, out UserBL user))
            {
                if (user.IsLoggedIn)
                {
                    if (yourPassword != user.Password)
                    {
                        throw new Exception("incorrect password");
                    }
                    if (newPassword == user.Password)
                    {
                        throw new Exception("new password must be different from your password");
                    }
                    user.Password = newPassword;
                }  
                else
                {
                    throw new Exception("you must sign in");
                }
            }
        }
    }
}
