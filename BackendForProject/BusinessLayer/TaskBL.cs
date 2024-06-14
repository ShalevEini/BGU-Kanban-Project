using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class TaskBL
    {
        internal int taskID;
        internal string title;
        internal string description;
        internal string creationTime;
        internal string dueDate;
        internal int column;

        internal TaskBL(string title, string description, string dueDate)
        {
            this.title = title;
            this.description = description;
            this.dueDate = dueDate;
            column = 1;
        }

        internal string Title
        {
            get => title;
            set
            {
                if(column == 3)
                {
                    throw new Exception("A task that is done can't be changed");
                }
                if (value == "")
                {
                    throw new Exception("Please write a title");
                }
                if(value.Length > 50)
                {
                    throw new Exception("Title must be at max 50 characters");
                }
                title = value;
            }
        }

        internal string Description
        {
            get => description;
            set
            {
                if (column == 3)
                {
                    throw new Exception("A task that is done can't be changed");
                }
                if (value.Length > 300)
                {
                    throw new ArgumentException("Description must be at max 300 characters");
                }
                description = value;
            }
        }

        internal string DueDate
        {
            get => dueDate;
            set
            {
                if (column == 3)
                {
                    throw new Exception("A task that is done can't be changed");
                }
                dueDate = value;
            }
        }

        internal int Column
        {
            get => column;
            set
            {
                column = value;
            }
        }
    }
}
