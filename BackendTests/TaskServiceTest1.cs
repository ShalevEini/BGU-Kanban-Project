using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendTests
{
    internal class TaskServiceTests1
    {
        ServiceFactory sf;
        public TaskServiceTests1(ServiceFactory serviceFactory)
        {
            this.sf = serviceFactory;
        }
        public void RunTests()
        {
            AddTask_test();
            UpdateTaskDueDate_test();
            UpdateTaskTitle_test();
            UpdateTaskDescription();
            AdvanceTask_test();
            AssignTask_test();
            DeleteData_test();
            LoadData_test();

        }

        /// <summary>
        /// The method checks the invalidity of adding a task to a non-existent board. 
        /// </summary>
        private void AddTask_test()
        {
            sf.us.Register("taskAgent@gmail.com", "123456Aa");
            sf.bs.CreateBoard("taskAgent@gmail.com", "board2");

            Response response = JsonSerializer.Deserialize<Response>(sf.ts.AddTask("taskAgent@gmail.com", "board1", "My title", "boardDescription", new DateTime(2030, 01, 01)));
            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Great, tasks are not allowed to be added to non-existent board: " + response.ErrorMessage);
            }
            else Console.WriteLine("Failed, tasks are not allowed to be added to non-existent board.");
        }

        /// <summary>
        /// The method checks the validity of changing the due date of a task. 
        /// </summary>
        private void UpdateTaskDueDate_test()
        {
            sf.ts.AddTask("taskAgent@gmail.com", "board2", "true title", "true description", new DateTime(2030, 01, 01));
            sf.ts.AssignTask("taskAgent@gmail.com", "board2", 0, 0, "taskAgent@gmail.com");

            Response response = JsonSerializer.Deserialize<Response>(sf.ts.UpdateTaskDueDate("taskAgent@gmail.com", "true title", 0, 0, new DateTime(2030, 01, 01)));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Failed, an existent task should be able be due-date changable.");
            }
            else Console.WriteLine("Success in changing a due date of a task.");
        }

        /// <summary>
        /// The method checks the validity of updating a title of a task. 
        /// </summary>
        private void UpdateTaskTitle_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.ts.UpdateTaskTitle("taskAgent@gmail.com", "board2", 0, 0, "true title new"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Failed, an existent task should be able be title changable.");
            }
            else Console.WriteLine("Success in changing a title of an existent task.");
        }

        /// <summary>
        /// The method checks the validity of changing the description of a task. 
        /// </summary>
        private void UpdateTaskDescription()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.ts.UpdateTaskDescription("taskAgent@gmail.com", "board2", 0, 0, "true description new"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Failed, an existent task should be able be description changable.");
            }
            else Console.WriteLine("Success in changing a description of an existent task.");
        }

        /// <summary>
        /// The method checks the validity of advancing an existent task. 
        /// </summary>
        private void AdvanceTask_test()
        {
            sf.ts.AssignTask("taskAgent@gmail.com", "board2", 0, 0, "taskAgent@gmail.com");
            Response response = JsonSerializer.Deserialize<Response>(sf.ts.AdvanceTask("taskAgent@gmail.com", "board2", 0, 0));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success in changing a title of an advancable task.");
            }
            else Console.WriteLine("Success in changing a title of an advancable task.");
        }

        /// <summary>
        /// The method checks the capability of assigning a specific user to a task of another user. 
        /// </summary>

        private void AssignTask_test()
        {
            sf.us.Register("assignee2@gmail.com", "123456Aa");
            sf.us.Register("assignee1@gmail.com", "123456Aa");
            sf.bs.JoinBoard("taskAgent@gmail.com", 0);
            sf.us.Logout("assignee1@gmail.com");
            sf.us.Login("taskAgent@gmail.com", "123456Aa");

            Response response = JsonSerializer.Deserialize<Response>(sf.ts.AssignTask("taskAgent@gmail.com", "board2", 1, 0, "assignee1@gmail.com"));

            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Success at assigning a user to a board.");
            }
            else Console.WriteLine("Failed, tried to assign an existent user to a board and failed.");

            response = JsonSerializer.Deserialize<Response>(sf.ts.AssignTask("taskAgent@gmail.com", "board2", 0, 0, "assignee2@gmail.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success, a user who did not join another user's board should not be able to be assigned a task.");
            }
            else Console.WriteLine("Failed, assigned an existent user you never joined to the board.");

            response = JsonSerializer.Deserialize<Response>(sf.ts.AssignTask("taskAgent@gmail.com", "board2", 0, 0, "assignee3@gmail.com"));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success, a user who does not exist should not be able to be assigned a task.");
            }
            else Console.WriteLine("Failed, assigned an non-existent.");
        }

        /// <summary>
        /// The method checks the ability to remove all tasks data. 
        /// </summary>
        private void DeleteData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.ts.DeleteData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire tasks data is deleted.");
            }
            else Console.WriteLine("Failed, could not delete task data.");
        }

        /// <summary>
        /// The method checks the ability to load all tasks data. 
        /// </summary>
        private void LoadData_test()
        {
            Response response = JsonSerializer.Deserialize<Response>(sf.ts.LoadData());
            if (response.ErrorMessage == null)
            {
                Console.WriteLine("Great, the entire tasks data is loaded.");
            }
            else Console.WriteLine("Failed, could not load the tasks data.");
        }
    }
}