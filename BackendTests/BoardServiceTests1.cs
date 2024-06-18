using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendTests
{
    internal class BoardServiceTests1
    {
        ServiceFactory sf;
        public BoardServiceTests1()
        {
            sf = new ServiceFactory();
        }
        public void RunTests()
        {
            CreateBoard_test();
            DeleteBoard_test();
            LimitColumn_test();
            GetColumnLimit_test();
            GetColumnName_test();
            GetColumn_test();
            InProgress_test();
        }

        /// <summary>
        /// The method checks the invalidity of creating a board to a non-existent user. 
        /// </summary>
        private void CreateBoard_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.CreateBoard("test@gmail.com", "test"));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, expected an error since there is no such user.");
            }


            sf.userService.Register("test@gmail.com", "123456Aa");
            sf.boardService.CreateBoard("test@gmail.com", "My Board");

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success, one board was created properly.");
            }
            sf.userService.Logout("test@gmail.com");
            sf.userService.Register("anotherOne@gmail.com", "123456Aa");
            sf.userService.Login("anotherOne@gmail.com", "123456Aa");


            response = JsonSerializer.Deserialize<Response>(sf.boardService.CreateBoard("anotherOne@gmail.com", "My Board"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Failed, two users can have the same board name.");
            }
            else Console.WriteLine("Great, two users now have two boards with the same name.");

            sf.userService.Logout("anotherOne@gmail.com");
            sf.userService.Login("test@gmail.com", "123456Aa");
            response = JsonSerializer.Deserialize<Response>(sf.boardService.CreateBoard("test@gmail.com", "My Board"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success, same name for different boards for one users are not allowed.");
            }
        }


        /// <summary>
        /// The method checks the invalidity of deleting a board of a non-logged in user. 
        /// </summary>
        private void DeleteBoard_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.DeleteBoard("hello@gmail.com", "My Board"));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, expected unability to remove a board from a non-logged in user.");
            }

        }


        /// <summary>
        /// The method checks the invalidity of limiting a non-existent column. 
        /// </summary>
        private void LimitColumn_test()
        {
            sf.userService.Register("test2@gmail.com", "123456Aa");
            sf.boardService.CreateBoard("test2@gmail.com", "board");
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.LimitColumn("test2@gmail.com", "board", -3, 10));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, there could be no column number -3.");
            }
            else Console.WriteLine("Success.");

        }

        /// <summary>
        /// The method checks the ability to recieve the true limit of a column. 
        /// </summary>
        private void GetColumnLimit_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.GetColumnLimit("test2@gmail.com", "board", 1));
            if (response.ReturnValue.ToString() == "-1")
            {
                Console.WriteLine("Success in getting column limit.");
            }
            else Console.WriteLine("Failure.");
        }

        /// <summary>
        /// The method checks the ability to get the name of a column. 
        /// </summary>
        private void GetColumnName_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.GetColumnName("test2@gmail.com", "board", 2));
            if (response.ReturnValue.ToString() == "Done")
            {
                Console.WriteLine("Success in getting the column name.");
            }
            else Console.WriteLine("Failure.");
        }

        /// <summary>
        /// The method checks the ability to retrieve a task from a certain column. 
        /// </summary>
        private void GetColumn_test()
        {
            sf.userService.Register("test@gmail.com", "123456Aa");
            sf.boardService.CreateBoard("test@gmail.com", "My Board");
            sf.taskService.AddTask("test@gmail.com", "My Board", "Task 1", "Description for Task 1", DateTime.Now);
            sf.taskService.AddTask("test@gmail.com", "My Board", "Task 2", "Description for Task 2", DateTime.Now);
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.GetColumn("test@gmail.com", "My Board", 0));
            TaskSL[] tasks = JsonSerializer.Deserialize<TaskSL[]>(response.ReturnValue.ToString());

            if (tasks.Length == 2)
            {
                Console.WriteLine("Success, retrieved tasks from the Backlog column.");
            }
            else
            {
                Console.WriteLine("Failed, expected 2 tasks in the Backlog column.");
            }
        }
        /// <summary>
        /// The method checks the ability to retrieve tasks from the in progress column
        /// </summary>
        private void InProgress_test()
        {
            sf.userService.Register("test@gmail.com", "123456Aa");
            sf.boardService.CreateBoard("test@gmail.com", "My Board");
            sf.taskService.AddTask("test@gmail.com", "My Board", "Task 1", "Description for Task 1", DateTime.Now);
            sf.taskService.AdvanceTask("test@gmail.com", "My Board", 0, 1);
            Response response = JsonSerializer.Deserialize<Response>(sf.boardService.InProgressTasks("test@gmail.com"));
            TaskSL[] tasks = JsonSerializer.Deserialize<TaskSL[]>(response.ReturnValue.ToString());

            if (tasks.Length == 1)
            {
                Console.WriteLine("Success, retrieved in-progress tasks.");
            }
            else
            {
                Console.WriteLine("Failed, expected 1 in-progress task.");
            }
        }
    }
}