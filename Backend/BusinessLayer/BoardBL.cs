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
        internal int BoardID;
        internal string Owner;
        internal List<TaskBL> BacklogTasks;
        internal List<TaskBL> InProgressTasks;
        internal List<TaskBL> DoneTasks;
        internal List<string> Members;

        internal BoardBL(string name, int boardID, string owner)
        {
            Name = name;
            BacklogLimit = -1;
            InProgressLimit = -1;
            DoneLimit = -1;
            BoardID = boardID;
            Owner = owner;
            BacklogTasks = new List<TaskBL>();
            InProgressTasks = new List<TaskBL>();
            DoneTasks = new List<TaskBL>();
            Members = new List<string>();
        }

        internal BoardBL(string name, int backlogLimit, int inprogressLimit, int doneLimit, int boardID, string owner)
        {
            Name = name;
            BacklogLimit = backlogLimit;
            InProgressLimit = inprogressLimit;
            DoneLimit = doneLimit;
            BoardID = boardID;
            BacklogTasks = new List<TaskBL>();
            InProgressTasks = new List<TaskBL>();
            DoneTasks = new List<TaskBL>();
            Owner = owner;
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
        
        internal void AddMember(string email)
        {
            Members.Add(email);
        }

        internal void RemoveMember(string email)
        {
            Members.Remove(email);
        }
    }
}

