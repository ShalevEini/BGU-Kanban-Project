using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardBL
    {
        internal string Name;
        internal int BacklogLimit;
        internal int InProgressLimit;
        internal int DoneLimit;
        internal List<TaskBL> BacklogTasks;
        internal List<TaskBL> InProgressTasks;
        internal List<TaskBL> DoneTasks;

        internal BoardBL(string name)
        {
            Name = name;
            BacklogLimit = -1;
            InProgressLimit = -1;
            DoneLimit = -1;
            BacklogTasks = new List<TaskBL>();
            InProgressTasks = new List<TaskBL>();
            DoneTasks = new List<TaskBL>();
        }

        internal BoardBL(string name, int backlogLimit, int inprogressLimit, int doneLimit)
        {
            Name = name;
            BacklogLimit = backlogLimit;
            InProgressLimit = inprogressLimit;
            DoneLimit = doneLimit;
            BacklogTasks = new List<TaskBL>();
            InProgressTasks = new List<TaskBL>();
            DoneTasks = new List<TaskBL>();
        }

        internal void AddTask(TaskBL task)
        {
            BacklogTasks.Add(task);
            if (BacklogLimit != -1 && BacklogTasks.Count >= BacklogLimit)
            {
                BacklogTasks.Remove(task);
                throw new Exception("Backlog limit reached");
            }            
        }        
    }
}

