using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class TaskBL
    {
        internal TaskDAO taskDAO;
        internal int TaskID;
        internal string Title;
        internal string Description;
        internal DateTime CreationTime;
        internal DateTime DueDate;
        internal int Column;
        internal string EmailAssignee;
        internal int BoardID;

        private const int MaxTitleLength = 50;
        private const int MaxDescriptionLength = 300;
        internal TaskBL(string title, string description, DateTime dueDate, int taskID, int boardID)
        {
            taskDAO = new TaskDAO(taskID, title, description, dueDate, EmailAssignee, boardID, Column, CreationTime);
            TaskID = taskID;
            UpdateTitle(title);
            UpdateDescription(description);
            CreationTime = DateTime.Now;
            DueDate = dueDate;
            Column = 0;
            EmailAssignee = null;
            BoardID = boardID;
            taskDAO.persist();
        }

        internal void UpdateTitle(string title)
        {
            if (Column == 2)
            {
                throw new Exception("A task that is done can't be changed");
            }
            if (title == null || title == "")
            {
                throw new Exception("Please write a title");
            }
            if (title.Length > MaxTitleLength)
            {
                throw new Exception("Title must be at max 50 characters");
            }
            Title = title;
            taskDAO.Title = title;
        }

        internal void UpdateDescription(string description)
        {
            if (Column == 2)
            {
                throw new Exception("A task that is done can't be changed");
            }
            if (description == null || description == "")
            {
                throw new Exception("Please write a title");
            }           
            if (description.Length > MaxDescriptionLength)
            {
                throw new Exception("Description must be at max 300 characters");
            }
            Description = description;
            taskDAO.Description = description;
        }

        internal void UpdateDueDate(DateTime dueDate)
        {
            if (Column == 2)
            {
                throw new Exception("A task that is done can't be changed");
            }
            DueDate = dueDate;
            taskDAO.DueDate = dueDate;
        }
    }
}
