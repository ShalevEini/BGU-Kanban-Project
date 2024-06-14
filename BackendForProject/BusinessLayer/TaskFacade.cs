using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class TaskFacade
    {
        private readonly Dictionary<int, TaskBL> _tasks = new Dictionary<int, TaskBL>();
        internal int idForTasks;

        internal void AddTask(string title, string description, string dueDate)
        {
            TaskBL task = new TaskBL(title, description, dueDate);
            task.taskID = idForTasks;
            idForTasks = idForTasks + 1;
            _tasks.Add(idForTasks, task);
        }

        internal void RemoveTask(int id)
        {
            _tasks.Remove(id);
        }

        internal void UpdateDueDate(int id, string dueDate)
        {
            _tasks[id].DueDate = dueDate;
        }

        internal void UpdateTitle(int id, string title)
        {
            _tasks[id].Title = title;
        }

        internal void UpdateDescription(int id, string description)
        {
            _tasks[id].Description = description;
        }

        internal void AdvanceTask(int id)
        {
            if (!(_tasks[id].Column == 3))
            {
                _tasks[id].Column = _tasks[id].Column + 1;
            }
        }
    }
}
