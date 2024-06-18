using IntroSE.Kanban.Backend.BusinessLayer;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskSL
    {
        internal int Id { get; private set; }   
        public DateTime CreationTime {  get; private set; }
        public string Title {  get; set; }
        public string Description {  get; set; }
        public DateTime DueDate {  get; set; }
       
        internal TaskSL(TaskBL task)
        {
            Id = task.TaskID;
            CreationTime = task.CreationTime;
            Title = task.Title;
            Description = task.Description;            
            DueDate = task.DueDate;
        }

        public TaskSL(int id, DateTime creationTime, string title, string description, DateTime dueDate)
        {
            Id = id;
            CreationTime = creationTime;
            Title = title;
            Description = description;
            DueDate = dueDate;
        }

        public TaskSL() { }
    }
}
