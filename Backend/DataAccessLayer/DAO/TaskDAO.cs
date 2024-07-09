using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAO
{
    internal class TaskDAO
    {
        private int taskID;
        private string title;
        private string description;
        private DateTime dueDate;
        private string emailAssignee;
        private int boardID;
        private int column;
        private DateTime creationTime;

        internal int TaskID
        {
            get => taskID;
            set
            {
                taskID = value;
                if (isPersistent) TaskController.Update(taskID, TaskIDColumnName, taskID);
            }
        }

        internal string Title
        {
            get => title;
            set
            {
                title = value;
                if (isPersistent) TaskController.Update(taskID, TitleColumnName, title);
            }
        }

        internal string Description
        {
            get => description;
            set
            {
                description = value;
                if (isPersistent) TaskController.Update(taskID, DescriptionColumnName, description);
            }
        }

        internal DateTime DueDate
        {
            get => dueDate;
            set
            {
                dueDate = value;
                if (isPersistent) TaskController.Update(taskID, DueDateColumnName, dueDate);
            }
        }

        internal string EmailAssignee
        {
            get => emailAssignee;
            set
            {
                emailAssignee = value;
                if (isPersistent) TaskController.Update(taskID, UserEmailAssigneeColumnName, emailAssignee);
            }
        }

        internal int BoardID
        {
            get => boardID;
            set
            {
                boardID = value;
                if (isPersistent) TaskController.Update(taskID, BoardIDColumnName, boardID);
            }
        }

        internal int Column
        {
            get => column;
            set
            {
                column = value;
                if (isPersistent) TaskController.Update(taskID, TaskColumnColumnName, column);
            }
        }

        internal DateTime CreationTime
        {
            get => creationTime;
            set
            {
                creationTime = value;
                if (isPersistent) TaskController.Update(taskID, CreationTimeColumnName, creationTime);
            }
        }

        internal TaskController TaskController { get; set; }
        internal string TaskIDColumnName = "taskID";
        internal string TitleColumnName = "title";
        internal string DescriptionColumnName = "description";
        internal string DueDateColumnName = "dueDate";
        internal string UserEmailAssigneeColumnName = "email";
        internal string BoardIDColumnName = "boardID";
        internal string TaskColumnColumnName = "column";
        internal string CreationTimeColumnName = "creationTime";
        private bool isPersistent = false;

        internal TaskDAO(int taskID, string title, string description, DateTime dueDate, string emailAssignee, int boardID, int column, DateTime creationTime)
        {
            TaskID = taskID;
            Title = title;
            Description = description;
            DueDate = dueDate;
            EmailAssignee = emailAssignee;
            BoardID = boardID;
            Column = column;
            CreationTime = creationTime;
            TaskController = new TaskController();
        }

        internal void persist()
        {
            TaskController.Insert(this);
            isPersistent = true;
        }
    }
}
