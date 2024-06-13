using BackendForProject.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UI
{
    internal class Tests
    {
        UserService userService;
        public Tests(UserService userService)
        {
            this.userService = userService;
        }

        public void runTests()
        {
            Response response = JsonSerializer.Deserialize<Response>(userService.Register("abc", "adc", "adds"));
            if(response.ErrorMessage != null)
            {
                Console.WriteLine("Failed:" +  response.ErrorMessage);
            }
            response = JsonSerializer.Deserialize<Response>(userService.Register("abc", "adc", "adds"));
            if (!response.isError)
            {
                Console.WriteLine("Success");
            }
        }
    }
}
