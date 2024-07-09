using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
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
        private UserController _userController;

        internal UserFacade()
        {
            this._users = new Dictionary<string, UserBL>();
            this._userController = new UserController();
        }

        internal void Register(string email, string password)
        {
            CheckProperInput(email, password);
            if (_users.ContainsKey(email))
            {
                throw new Exception($"Username {email} already exists");
            }
            UserBL user = new UserBL(email, password);
            _users.Add(email, user);
            user.IsLoggedIn = true;
        }

        internal void Login(string email, string password)
        {
            CheckProperInput(email, password);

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

        internal void Logout(string email)
        {
            CheckProperInput(email);

            UserBL user = GetUser(email);
            if (!user.IsLoggedIn)
            {
                throw new Exception($"User {email} is not logged in");
            }
            user.IsLoggedIn = false;
        }

        internal void ChangePassword(string email, string currentPassword, string newPassword)
        {
            CheckProperInput(email, currentPassword, newPassword);
            CheckLogin(email);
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

        internal UserBL GetUser(string email)
        {
            CheckProperInput(email);

            if (!_users.TryGetValue(email, out UserBL user))
            {
                throw new Exception($"User {email} not found");
            }
            return user;
        }

        internal void DeleteData()
        {
            _userController.DeleteData();
        }

        internal void LoadData()
        {
            List<UserDAO> usersFromDB = _userController.SelectAllUsers();
            foreach (UserDAO userDAO in usersFromDB)
            {
                UserBL userBL = new UserBL(userDAO.Email, userDAO.Password);
                _users[userDAO.Email] = userBL;
            }
        }

        private void CheckLogin(string email)
        {
            if (!GetUser(email).IsLoggedIn)
            {
                throw new Exception("Please sign in");
            }
        }

        private void CheckProperInput(string input1)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
        }

        private void CheckProperInput(string input1, string input2)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
            if (string.IsNullOrEmpty(input2)) { throw new ArgumentNullException(nameof(input2)); }
        }

        private void CheckProperInput(string input1, string input2, string input3)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
            if (string.IsNullOrEmpty(input2)) { throw new ArgumentNullException(nameof(input2)); }
            if (string.IsNullOrEmpty(input3)) { throw new ArgumentNullException(nameof(input3)); }
        }
    }
}
