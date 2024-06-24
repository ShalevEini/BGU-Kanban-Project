using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(UserService));
        internal UserFacade _userFacade;

        public UserService()
        {
            _userFacade = new UserFacade();
        }

        /// <summary>
        /// Registers a new user with the specified email and password and signs them in.
        /// </summary>
        /// <param name="email">The email address of the user to register.</param>
        /// <param name="password">The password for the new user.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string Register(string email, string password)
        {
            try
            {
                _userFacade.Register(email, password);
                log.Info($"User registered and signed in: {email}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to register user: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Logs in the user with the specified email and password.
        /// </summary>
        /// <param name="email">The email address of the user to log in.</param>
        /// <param name="password">The password of the user.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success and includes the email address of the user; otherwise, returns an error message.</returns>
        public string Login(string email, string password)
        {
            try
            {
                _userFacade.Login(email, password);
                log.Info($"User signed in: {email}");
                return JsonSerializer.Serialize(new Response(null, email));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to sign in: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Logs out the user with the specified email.
        /// </summary>
        /// <param name="email">The email address of the user to log out.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string Logout(string email)
        {
            try
            {
                _userFacade.Logout(email);
                log.Info($"User signed out: {email}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to sign out: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Changes the password for the user with the specified email.
        /// </summary>
        /// <param name="email">The email address of the user whose password is to be changed.</param>
        /// <param name="currentPassword">The current password of the user.</param>
        /// <param name="newPassword">The new password for the user.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string ChangePassword(string email, string currentPassword, string newPassword)
        {
            try
            {
                _userFacade.ChangePassword(email, currentPassword, newPassword);
                log.Info($"Password changed for user: {email}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to change password: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }
    }
}
