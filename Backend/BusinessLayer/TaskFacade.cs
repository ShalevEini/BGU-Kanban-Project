using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DAO;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class TaskFacade
    {
        internal readonly Dictionary<int, TaskBL> _tasks;
        private readonly BoardFacade _boardFacade;
        private int tasksID;
        internal TaskController _taskController;

        internal TaskFacade(BoardFacade boardFacade)
        {
            this._tasks = new Dictionary<int, TaskBL>();
            this._boardFacade = boardFacade ?? throw new ArgumentNullException(nameof(boardFacade));
            this.tasksID = 0;
            this._taskController = new TaskController();
        }

        internal void AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            CheckProperInput(email, boardName, title, description);
            CheckLogin(email);
            if (dueDate <= DateTime.Now) { throw new Exception("Invalid due date"); }

            BoardBL board =_boardFacade.GetBoard(email, boardName);
            if (!board.Members.Contains(email))
            {
                throw new Exception("Only members can add tasks");
            }
            TaskBL task = new TaskBL(title, description, dueDate, tasksID, board.BoardID + 1);
            tasksID++;
            _tasks.Add(task.TaskID, task);
            board.AddTask(task);
        }

        internal void UpdateDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);
            if (dueDate <= DateTime.Now) { throw new Exception("Invalid due date"); }
            if(columnOrdinal > 2 || columnOrdinal < 0) { throw new ArgumentOutOfRangeException(nameof(columnOrdinal)); }

            CheckAssignee(email, taskId);
            GetTask(taskId).UpdateDueDate(dueDate);               
        }

        internal void UpdateTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            CheckProperInput(email, boardName, title);
            CheckLogin(email);
            if (columnOrdinal > 2 || columnOrdinal < 0) { throw new ArgumentOutOfRangeException(nameof(columnOrdinal)); }

            CheckAssignee(email, taskId);
            GetTask(taskId).UpdateTitle(title);
        }

        internal void UpdateDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            CheckProperInput(email,boardName, description);
            CheckLogin(email);
            if (columnOrdinal > 2 || columnOrdinal < 0) { throw new ArgumentOutOfRangeException(nameof(columnOrdinal)); }
            
            CheckAssignee(email, taskId);
            GetTask(taskId).UpdateDescription(description);
        }

        internal void AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);
            if (columnOrdinal > 2 || columnOrdinal < 0) { throw new ArgumentOutOfRangeException(nameof(columnOrdinal)); }

            CheckAssignee(email, taskId);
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
            task.taskDAO.Column++;
        }

        internal TaskBL GetTask(int taskId)
        {
            if (!_tasks.ContainsKey(taskId))
            {
                throw new Exception("Task ID not found");
            }
            return _tasks[taskId];
        }

        internal void CheckAssignee(string email, int taskID)
        {
            CheckProperInput(email);
            
            if (_tasks[taskID].EmailAssignee != email)
            {
                throw new Exception("You are not the assignee of this task");
            }
        }

        internal void AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            CheckProperInput(email,boardName, emailAssignee);
            CheckLogin(email);
            if (columnOrdinal > 2 || columnOrdinal < 0) { throw new ArgumentOutOfRangeException(nameof(columnOrdinal)); }

            _boardFacade._userFacade.GetUser(emailAssignee);
            TaskBL task = GetTask(taskID);
            if (boardName != _boardFacade.GetBoardName(taskID)) { throw new Exception("Invalid board name"); }
            if (task.Column != columnOrdinal) { throw new Exception("Invalid columnOrdinal"); }
            if (task.EmailAssignee == null)
            {
                GetTask(taskID).EmailAssignee = emailAssignee;
                GetTask(taskID).taskDAO.EmailAssignee = emailAssignee;
            }
            else
            {
                CheckAssignee(email, taskID);
                GetTask(taskID).EmailAssignee = emailAssignee;
                GetTask(taskID).taskDAO.EmailAssignee = emailAssignee;
            }                
        }

        internal void DeleteData()
        {
            _taskController.DeleteData();
        }

        internal void LoadData()
        {
            List<TaskDAO> taskDAOs = _taskController.SelectAllTasks();
            foreach (TaskDAO taskDAO in taskDAOs)
            {
                TaskBL taskBL = new TaskBL(
                    taskDAO.Title,
                    taskDAO.Description,
                    taskDAO.DueDate,
                    taskDAO.TaskID,
                    taskDAO.BoardID)
                {
                    Column = taskDAO.Column,
                    CreationTime = taskDAO.CreationTime,
                    EmailAssignee = taskDAO.EmailAssignee
                };
                _tasks[taskDAO.TaskID] = taskBL;
            }
            if (taskDAOs.Count > 0)
            {
                tasksID = taskDAOs.Max(task => task.TaskID) + 1;
            }
            else
            {
                tasksID = 0;
            }
        }

        internal Dictionary<int, TaskBL> GetTasks()
        {
            return _tasks;
        }

        private void CheckLogin(string email)
        {
            if (!_boardFacade._userFacade.GetUser(email).IsLoggedIn)
            {
                throw new Exception("Please sign in");
            }
        }
        private void CheckProperInput(string input1)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
        }

        private void CheckProperInput(string input1, string input2)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
            if (string.IsNullOrEmpty(input2)) { throw new ArgumentNullException(nameof(input2)); }
        }

        private void CheckProperInput(string input1, string input2, string input3)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
            if (string.IsNullOrEmpty(input2)) { throw new ArgumentNullException(nameof(input2)); }
            if (string.IsNullOrEmpty(input3)) { throw new ArgumentNullException(nameof(input3)); }
        }

        private void CheckProperInput(string input1, string input2, string input3, string input4)
        {
            if (string.IsNullOrEmpty(input1)) { throw new ArgumentNullException(nameof(input1)); }
            if (string.IsNullOrEmpty(input2)) { throw new ArgumentNullException(nameof(input2)); }
            if (string.IsNullOrEmpty(input3)) { throw new ArgumentNullException(nameof(input3)); }
            if (string.IsNullOrEmpty(input4)) { throw new ArgumentNullException(nameof(input4)); }
        }
    }
}