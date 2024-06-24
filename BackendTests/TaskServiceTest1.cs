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
        public TaskServiceTests1()
        {
            sf = new ServiceFactory();
        }
        public void RunTests()
        {
            AddTask_test();
            UpdateTaskDueDate_test();
            UpdateTaskTitle_test();
            UpdateTaskDescription();
            AdvanceTask_test();
        }

        /// <summary>
        /// The method checks the invalidity of adding a task to a non-existent board. 
        /// </summary>
        private void AddTask_test()
        {
            sf.userService.Register("test@gmail.com", "123456Aa");
            sf.boardService.CreateBoard("test@gmail.com", "board2");

            Response response = JsonSerializer.Deserialize<Response>(sf.taskService.AddTask("test@gmail.com", "board1", "My title", "boardDescription", DateTime.Now));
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
            sf.taskService.AddTask("test@gmail.com", "board2", "true title", "true description", DateTime.Now);

            Response response = JsonSerializer.Deserialize<Response>(sf.taskService.UpdateTaskDueDate("test@gmail.com", "true title", 0, 0, DateTime.Today));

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
            Response response = JsonSerializer.Deserialize<Response>(sf.taskService.UpdateTaskTitle("test@gmail.com", "true title", 0, 0, "true title new"));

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
            Response response = JsonSerializer.Deserialize<Response>(sf.taskService.UpdateTaskDescription("test@gmail.com", "true title new", 0, 0, "true description new"));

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
            Response response = JsonSerializer.Deserialize<Response>(sf.taskService.AdvanceTask("test@gmail.com", "true board", 0, 0));

            if (response.ErrorMessage != null)
            {
                Console.WriteLine("Success in changing a title of an advancable task.");
            }
            else Console.WriteLine("Success in changing a title of an advancable task.");
        }
    }
}