using Backend.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class TaskSL
    {
        private readonly TaskFacade _taskFacade;

        public TaskSL()
        {
            _taskFacade = new TaskFacade();
        }

        public void AddTask(string title)
        {
            _taskFacade.AddTask(title);
        }

        public void RemoveTask(long taskID)
        {
            _taskFacade.RemoveTask(taskID);
        }

        public void UpdateTaskDueDate(long taskID, string dueDate)
        {
            _taskFacade.UpdateTaskDueDate(taskID, dueDate);
        }

        public void UpdateTaskTitle(long taskID, string title)
        {
            _taskFacade.UpdateTaskTitle(taskID, title);
        }

        public void UpdateTaskDescription(long taskID, string description)
        {
            _taskFacade.UpdateTaskDescription(taskID, description);
        }

        public void AdvanceTask(long taskID)
        {
            _taskFacade.AdvanceTask(taskID);
        }
    }
}
