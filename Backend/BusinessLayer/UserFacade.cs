using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class UserFacade
    {
        private readonly Dictionary<string, UserBL> _users;

        internal UserFacade()
        {
            this._users = new Dictionary<string, UserBL>();
        }

        internal void Register(string email, string password)
        {
            if (_users.ContainsKey(email))
            {
                throw new Exception($"Username {email} already exists");
            }
            UserBL user = new UserBL(email, password);
            _users.Add(email, user);
            user.IsLoggedIn = true;
        }

        public void Login(string email, string password)
        {
            UserBL user = GetUser(email);
            if (user.Password == password)
            {
                if (user.IsLoggedIn)
                {
                    throw new Exception($"User {email} is already logged in");
                }
                else
                    user.IsLoggedIn = true;
            }
            else
            {
                throw new Exception("Invalid password");
            }
        }

        public void Logout(string email)
        {
            UserBL user = GetUser(email);
            if (!user.IsLoggedIn)
            {
                throw new Exception($"User {email} is not logged in");
            }
            user.IsLoggedIn = false;
        }

        internal void ChangePassword(string email, string currentPassword, string newPassword)
        {
            if (GetUser(email).IsLoggedIn)
            {
                UserBL user = GetUser(email);
                if (user.Password != currentPassword)
                {
                    throw new Exception("Incorrect password");
                }
                if (newPassword == currentPassword)
                {
                    throw new Exception("New password must be different from the current password");
                }
                user.Password = newPassword;
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal UserBL GetUser(string email)
        {
            if (!_users.TryGetValue(email, out UserBL user))
            {
                throw new Exception($"User {email} not found");
            }
            return user;
        }
    }
}
