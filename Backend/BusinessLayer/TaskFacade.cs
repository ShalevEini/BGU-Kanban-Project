using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class TaskFacade
    {
        private readonly Dictionary<int, TaskBL> _tasks;
        private readonly BoardFacade _boardFacade;
        private int someID;

        internal TaskFacade(BoardFacade boardFacade)
        {
            _tasks = new Dictionary<int, TaskBL>();
            _boardFacade = boardFacade ?? throw new ArgumentNullException(nameof(boardFacade));
            this.someID = 0;
        }

        internal void AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            if (_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                TaskBL task = new TaskBL(title, description, dueDate, someID);
                someID++;
                _tasks.Add(task.TaskID, task);
                _boardFacade.GetBoard(email, boardName).AddTask(task);
                    
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void UpdateDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            if (_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                GetTask(taskId).UpdateDueDate(dueDate);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void UpdateTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            if (_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                GetTask(taskId).UpdateTitle(title);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void UpdateDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            if (_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                GetTask(taskId).UpdateDescription(description);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            if (_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                BoardBL board = _boardFacade.GetBoard(email, boardName);
                TaskBL task = GetTask(taskId);                
                switch (columnOrdinal)
                {
                    case 0:                        
                        if (board.InProgressLimit == -1 || board.InProgressTasks.Count >= board.InProgressLimit)
                        {
                            board.BacklogTasks.Remove(task);
                            board.InProgressTasks.Add(task);
                        }                            
                        break;
                    case 1:
                        if (board.DoneLimit == -1 || board.DoneTasks.Count >= board.DoneLimit)
                        {
                            board.InProgressTasks.Remove(task);
                            board.DoneTasks.Add(task);
                        }                            
                        break;
                    case 2:
                        throw new Exception("A task that is done can't be advanced");                        
                    default:
                        throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Invalid column ordinal");
                }
                task.Column++; 
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal TaskBL GetTask(int taskId)
        {
            if (!_tasks.ContainsKey(taskId))
            {
                throw new Exception("Task ID not found");
            }
            return _tasks[taskId];
        }
    }
}