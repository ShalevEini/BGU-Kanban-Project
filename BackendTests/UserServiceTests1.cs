using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendTests.Tests_by_Ido
{
    internal class UserServiceTests1
    {
        ServiceFactory sf;
        public UserServiceTests1() 
        {
            sf = new ServiceFactory();
        }
        public void runTests()
        {
            Register_test();
            Login_test();
            Logout_test();
            ChangePassword_test();
        }
        private void Register_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.userService.Register("test@gmail.com", "123456"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, it is not good because: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failure in password setting.");

            response = JsonSerializer.Deserialize<Response>(sf.userService.Register("test@gmail.com", "123456AA"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, it is not good because: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failure in password setting.");

            response = JsonSerializer.Deserialize<Response>(sf.userService.Register("test@gmail.com", "123456Aa"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success in setting a proper password.");
            }
            else Console.WriteLine("Failure in setting a proper password.");
        }
        private void Login_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.userService.Login("test@gmail.com", "123456Aa"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, the user should already be logged in: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, the user should not be able to log in twice.");

            sf.userService.Logout("test@gmail.com");
            response = JsonSerializer.Deserialize<Response>(sf.userService.Login("no-one@gmail.com", "123456Aa"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-registed user is allowed to log in: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, a non-registed user managed to log in.");
        }
        private void Logout_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.userService.Logout("test@gmail.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-logged in user is allowed to log out: " + response.ErrorMessage);
            }
            else Console.WriteLine("There's no possibility to log out an already logged out user.");

            response = JsonSerializer.Deserialize<Response>(sf.userService.Logout("hello@walla.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-registed user is not allowed to log out: " + response.ErrorMessage);
            }
            else Console.WriteLine("There's no possibility to log out an non-registered user.");
        }
        private void ChangePassword_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.userService.ChangePassword("test@gmail.com", "123456Aa", "123456Bb"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, no non-logged in user is not allowed to change password: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, a non-logged in user should not be allowed to change password");
            sf.userService.Login("test@gmail.com", "123456Aa");

            response = JsonSerializer.Deserialize<Response>(sf.userService.ChangePassword("test@gmail.com", "123456Aa", "123456BB"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, a password can always be changed to something else properly: " + response.ErrorMessage);
            }
        }


    }
}