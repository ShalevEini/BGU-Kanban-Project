// See https://aka.ms/new-console-template for more information
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;
using System.Reflection;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using Microsoft.VisualBasic;
using log4net;
using log4net.Config;
using BackendTests;

namespace IntroSE.Kanban.BackendTests
{
    public class Program
    {
        static void Main(string[] args)
        {
            ServiceFactory serviceFactory = new ServiceFactory();
            BoardServiceTests1 boardTests1 = new BoardServiceTests1(serviceFactory);
            TaskServiceTests1 taskTests1 = new TaskServiceTests1(serviceFactory);
            UserServiceTests1 userServiceTests1 = new UserServiceTests1(serviceFactory);
            boardTests1.RunTests();
            taskTests1.RunTests();
            userServiceTests1.RunTests();
            serviceFactory.DeleteData();
        }        
    }
}
