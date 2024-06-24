// See https://aka.ms/new-console-template for more information
using BackendTests;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;

namespace IntroSE.Kanban.BackendTests
{
    public class Program
    {
        static void Main(string[] args)
        {
            UserServiceTests1 userServiceTests1 = new UserServiceTests1();
            BoardServiceTests1 boardServiceTests1 = new BoardServiceTests1();
            TaskServiceTests1 taskServiceTests1 = new TaskServiceTests1();
            userServiceTests1.RunTests();
            boardServiceTests1.RunTests();
            taskServiceTests1.RunTests();
        }        
    }
}
