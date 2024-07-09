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
        public BoardServiceTests1(ServiceFactory serviceFactory)
        {
            this.sf = serviceFactory;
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
            GetUserBoards_test();
            JoinBoard_test();
            LeaveBoard_test();
            GetBoardName_test();
            TransferOwnership_test();
            DeleteData_test();
            LoadData_test();
        }

        /// <summary>
        /// The method checks the invalidity of creating a board to a non-existent user. 
        /// </summary>
        private void CreateBoard_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.CreateBoard("test@gmail.com", "test"));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, expected an error since there is no such user.");
            }


            sf.us.Register("test@gmail.com", "123456Aa");
            sf.bs.CreateBoard("test@gmail.com", "My Board");

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success, one board was created properly.");
            }
            sf.us.Logout("test@gmail.com");
            sf.us.Register("anotherOne@gmail.com", "123456Aa");
            sf.us.Login("anotherOne@gmail.com", "123456Aa");


            response = JsonSerializer.Deserialize<Response>(sf.bs.CreateBoard("anotherOne@gmail.com", "My Board"));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Failed, two users can have the same board name.");
            }
            else Console.WriteLine("Great, two users now have two boards with the same name.");

            sf.us.Logout("anotherOne@gmail.com");
            sf.us.Login("test@gmail.com", "123456Aa");
            response = JsonSerializer.Deserialize<Response>(sf.bs.CreateBoard("test@gmail.com", "My Board"));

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
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.DeleteBoard("hello@gmail.com", "My Board"));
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
            sf.us.Register("test2@gmail.com", "123456Aa");
            sf.bs.CreateBoard("test2@gmail.com", "board");
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.LimitColumn("test2@gmail.com", "board", -3, 10));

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
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.GetColumnLimit("test2@gmail.com", "board", 1));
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
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.GetColumnName("test2@gmail.com", "board", 2));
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
            sf.us.Register("test@gmail.com", "123456Aa");
            sf.bs.CreateBoard("test@gmail.com", "My Board");
            sf.ts.AddTask("test@gmail.com", "My Board", "Task 1", "Description for Task 1", new DateTime(2030, 01, 01));
            sf.ts.AddTask("test@gmail.com", "My Board", "Task 2", "Description for Task 2", new DateTime(2030, 01, 01));
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.GetColumn("test@gmail.com", "My Board", 0));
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
            sf.us.Register("test@gmail.com", "123456Aa");
            sf.bs.CreateBoard("test@gmail.com", "My Board");
            sf.ts.AddTask("test@gmail.com", "My Board", "Task 1", "Description for Task 1", new DateTime(2030, 01, 01));
            sf.ts.AdvanceTask("test@gmail.com", "My Board", 0, 1);
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.InProgressTasks("test@gmail.com"));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success at retrieving in-progress tasks.");
            }
            else Console.WriteLine("Failed to retrieve in-progress tasks.");
        }

        /// <summary>
        /// The method checks the capability of getting user's board.
        /// </summary>
        private void GetUserBoards_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.GetUserBoards("test@gmail.com"));
            List<int> boards = JsonSerializer.Deserialize<List<int>>(response.ReturnValue.ToString());
            if (boards.Count() == 1)
            {
                Console.WriteLine("Success, retrieved tested user boards.");
            }
            else
            {
                Console.WriteLine("Failed, expected 1 boards to be receieved.");
            }

        }
        /// <summary>
        /// The method checks the ability of user to join a board.
        /// </summary>
        private void JoinBoard_test()
        {
            sf.us.Register("userToBeJoined@gmail.com", "123456Aa");
            sf.bs.CreateBoard("userToBeJoined@gmail.com", "Board 0");
            sf.bs.CreateBoard("userToBeJoined@gmail.com", "Board 1");
            sf.bs.CreateBoard("userToBeJoined@gmail.com", "Board 2");
            sf.us.Login("test@gmail.com", "123456Aa");

            Response response = JsonSerializer.Deserialize<Response>(sf.bs.JoinBoard("userToBeJoined@gmail.com", 5));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, there should be no board with the given index 5 to be adding a user to.");
            }
            else Console.WriteLine("Success in realizing incapability of adding a user to a non-existent board.");

            response = JsonSerializer.Deserialize<Response>(sf.bs.JoinBoard("userToBeJoined@gmail.com", 2));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success in adding a member to a board.");
            }
            else Console.WriteLine("Failed, expected user to be added to an existent board.");



        }

        /// <summary>
        /// The method checks the ability of user to leave a board he previously joined.
        /// </summary>
        private void LeaveBoard_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.LeaveBoard("userToBeJoined@gmail.com", 2));
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success in leaving an existent board.");
            }
            else Console.WriteLine("Failed at leaving an existent board.");

            response = JsonSerializer.Deserialize<Response>(sf.bs.LeaveBoard("test@gmail.com", 0));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, you should not be able to leave your own board.");
            }
            else Console.WriteLine("Success at realizing that you cannot leave your own board.");

            response = JsonSerializer.Deserialize<Response>(sf.bs.LeaveBoard("test@gmail.com", 10));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Failed, you should not be able to leave a non-existent board.");
            }
            else Console.WriteLine("Success at realizing that you cannot leave a non-existent board.");
        }

        /// <summary>
        /// The method checks the capability of getting a board's name by an ID.
        /// </summary>
        private void GetBoardName_test()
        {
            sf.us.Register("myboardtest@gmail.com", "123456Aa");
            sf.bs.CreateBoard("myboardtest@gmail.com", "My board name");
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.GetBoardName(0));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success at getting a board name.");
                Console.WriteLine("The result is " + response.ReturnValue.ToString());
            }
            else Console.WriteLine("Failed of getting a board name.");
        }

        /// <summary>
        /// The method checks the capability of transferring the ownership of a user's board.
        /// </summary>
        private void TransferOwnership_test()
        {
            sf.us.Register("t2@gmail.com", "123456Aa");
            sf.us.Register("t1@gmail.com", "123456Aa");
            sf.bs.CreateBoard("t1@gmail.com", "t1");
            sf.bs.JoinBoard("t2@gmail.com", 7);
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.TransferOwnership("t1@gmail.com", "t2@gmail.com", "t1"));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success at transferring ownership.");

                sf.us.Login("t2@gmail.com", "123456Aa");
                if (sf.bs.GetBoardName(0).Equals("t1"))
                {
                    Console.WriteLine("Success at getting the name of a transferred board right.");
                }
            }
            else Console.WriteLine("Fail at transferring ownership.");
        }

        /// <summary>
        /// The method checks the ability to remove all board data. 
        /// </summary>
        private void DeleteData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.DeleteData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire boards data is deleted.");
            }
            else Console.WriteLine("Failed, could not delete boards data.");
        }

        /// <summary>
        /// The method checks the ability to load all board data. 
        /// </summary>
        private void LoadData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.bs.LoadData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire boards data is loaded.");
            }
            else Console.WriteLine("Failed, could not load boards data.");
        }
    }
}