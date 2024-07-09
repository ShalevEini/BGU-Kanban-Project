using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendTests
{
    internal class UserServiceTests1
    {
        ServiceFactory sf;
        public UserServiceTests1(ServiceFactory serviceFactory)
        {
            this.sf = serviceFactory;
        }
        public void RunTests()
        {
            Register_test();
            Login_test();
            Logout_test();
            ChangePassword_test();
            DeleteData_test();
            LoadData_test();

        }

        /// <summary>
        /// The method checks the validity of the registration process, testing the validity of the passwords as well. 
        /// </summary>
        private void Register_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.Register("test@gmail.com", "123456"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, it is not good because: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failure in password setting.");

            response = JsonSerializer.Deserialize<Response>(sf.us.Register("test@gmail.com", "123456AA"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, it is not good because: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failure in password setting.");

            response = JsonSerializer.Deserialize<Response>(sf.us.Register("test@gmail.com", "123456Aa"));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success in setting a proper password.");
            }
            else Console.WriteLine("Failure in setting a proper password.");
        }

        /// <summary>
        /// The method checks the ability to log in only once, and the incapability of logging to in to a non-existent user. 
        /// </summary>
        private void Login_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.Login("test@gmail.com", "123456Aa"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, the user should already be logged in: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, the user should not be able to log in twice.");

            sf.us.Logout("test@gmail.com");
            response = JsonSerializer.Deserialize<Response>(sf.us.Login("no-one@gmail.com", "123456Aa"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-registed user is allowed to log in: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, a non-registed user managed to log in.");
        }

        /// <summary>
        /// The method checks the invalidity of a user logging out when he was not logged in, in the first place.
        /// </summary>
        private void Logout_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.Logout("test@gmail.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-logged in user is allowed to log out: " + response.ErrorMessage);
            }
            else Console.WriteLine("There's no possibility to log out an already logged out user.");

            response = JsonSerializer.Deserialize<Response>(sf.us.Logout("hello@walla.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-registed user is not allowed to log out: " + response.ErrorMessage);
            }
            else Console.WriteLine("There's no possibility to log out an non-registered user.");
        }

        /// <summary>
        /// The method checks the invalidity of changing a password of a non-logged in user. 
        /// </summary>
        private void ChangePassword_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.ChangePassword("test@gmail.com", "123456Aa", "123456Bb"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-logged in user is not allowed to change password: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, a non-logged in user should not be allowed to change password");
            sf.us.Login("test@gmail.com", "123456Aa");

            response = JsonSerializer.Deserialize<Response>(sf.us.ChangePassword("test@gmail.com", "123456Aa", "123456BB"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, a password can always be changed to something else properly: " + response.ErrorMessage);
            }
        }

        /// <summary>
        /// The method checks the ability to remove all user data. 
        /// </summary>

        private void DeleteData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.DeleteData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire user data is deleted.");
            }
            else Console.WriteLine("Failed, could not delete an existent user data.");
        }

        /// <summary>
        /// The method checks the ability to load all user data. 
        /// </summary>
        private void LoadData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.us.LoadData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire user data is loaded.");
            }
            else Console.WriteLine("Failed, could not load the user data.");
        }

    }
}
