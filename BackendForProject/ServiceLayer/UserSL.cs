using Backend.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class UserSL
    {
        private readonly UserFacade _userFacade;

        public UserSL()
        {
            _userFacade = new UserFacade();
        }

        public void Register(string email, string username, string password)
        {
            _userFacade.Register(email, username, password);
        }

        public void SignIn(string username, string password)
        {
            _userFacade.SignIn(username, password);
        }

        public void SignOut(string username)
        {
            _userFacade.SignOut(username);
        }

        public void ChangePassword(string username, string oldPassword, string newPassword)
        {
            _userFacade.ChangePassword(username, oldPassword, newPassword);
        }
    }
}
