using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardBL
    {
        internal BoardDAO boardDAO;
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
            boardDAO = new BoardDAO(Name, BacklogLimit, InProgressLimit, DoneLimit, BoardID, Owner, SerializeTasks());
            boardDAO.persist();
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
            boardDAO = new BoardDAO(Name, BacklogLimit, InProgressLimit, DoneLimit, BoardID, Owner, SerializeTasks());
            boardDAO.persist();
        }

        internal void AddTask(TaskBL task)
        {
            if (BacklogLimit != -1 && BacklogTasks.Count >= BacklogLimit)
            {
                throw new Exception("Backlog limit reached");
            }
            BacklogTasks.Add(task);
        }
        
        internal void AddMember(string email)
        {
            Members.Add(email);
        }

        internal void RemoveMember(string email)
        {
            Members.Remove(email);
        }

        internal string SerializeTasks()
        {
            var allTasks = new
            {
                BacklogTasks,
                InProgressTasks,
                DoneTasks
            };
            return JsonSerializer.Serialize(allTasks);
        }

        internal void DeserializeTasks(string tasksJson)
        {
            if (!string.IsNullOrEmpty(tasksJson))
            {
                var allTasks = JsonSerializer.Deserialize<AllTasks>(tasksJson);
                BacklogTasks = allTasks.BacklogTasks ?? new List<TaskBL>();
                InProgressTasks = allTasks.InProgressTasks ?? new List<TaskBL>();
                DoneTasks = allTasks.DoneTasks ?? new List<TaskBL>();
            }
        }

        private class AllTasks
        {
            internal List<TaskBL> BacklogTasks { get; set; }
            internal List<TaskBL> InProgressTasks { get; set; }
            internal List<TaskBL> DoneTasks { get; set; }
        }
    }
}

