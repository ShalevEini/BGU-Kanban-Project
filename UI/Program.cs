using BackendForProject.ServiceLayer;
using System.Text.Json;

namespace UI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserService us = new UserService();
            Console.WriteLine(us.Register("abc@", "Leon123", "Heyyyyy69"));
            Console.WriteLine(us.Register("abc@", "Leon123", "Heyyyyy69"));

            //Response response = JsonSerializer.Deserialize<Response>(us.Register("abc", "adc", "adds"));
            //Console.WriteLine(response.ErrorMessage);
        }
    }
}