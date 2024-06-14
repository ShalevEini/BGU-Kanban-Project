using BackendForProject.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class TaskService
    {
        TaskFacade taskFacade;

        public TaskFacade()
        {
            this.taskFacade = new TaskFacade();
        }

        public string AddTask(string title)
        {
            try
            {
                taskFacade.AddTask(title);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        public string RemoveTask(long taskID)
        {
            try
            {
                taskFacade.RemoveTask(taskID);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        public void UpdateTaskDueDate(long taskID, string dueDate)
        {
            try
            {
                taskFacade.UpdateTaskDueDate(taskID,dueDate);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }

        public void UpdateTaskTitle(long taskID, string title)
        {
            try
            {
                taskFacade.UpdateTaskTitle(taskID, title);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }

        public void UpdateTaskDescription(long taskID, string description)
        {
            try
            {
                taskFacade.UpdateTaskDescription(taskID, description);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }

        public void AdvanceTask(long taskID)
        {
            try
            {
                taskFacade.AdvanceTask(taskID);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }
    }
}
