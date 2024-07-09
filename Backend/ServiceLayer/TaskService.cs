using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        internal readonly ILog log;
        private readonly TaskFacade _taskFacade;
        private readonly BoardService _boardService;

        public TaskService(BoardService boardService)
        {
            _boardService = boardService;
            _taskFacade = new TaskFacade(_boardService._boardFacade);
            this.log = _boardService.log;
        }

        /// <summary>
        /// Adds a new task to the specified board for the user with the given email address.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="title">The title of the task.</param>
        /// <param name="description">The description of the task.</param>
        /// <param name="dueDate">The due date of the task.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            try
            {
                _taskFacade.AddTask(email, boardName, title, description, dueDate);
                log.Info($"Task added: {title}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to add task: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Updates the due date of the task with the specified ID in the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column containing the task.</param>
        /// <param name="taskId">The ID of the task to be updated.</param>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {
            try
            {
                _taskFacade.UpdateDueDate(email, boardName, columnOrdinal, taskId, dueDate);
                log.Info($"Task due date updated: {taskId}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to update task due date: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Updates the title of the task with the specified ID in the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column containing the task.</param>
        /// <param name="taskId">The ID of the task to be updated.</param>
        /// <param name="title">The new title for the task.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {
            try
            {
                _taskFacade.UpdateTitle(email, boardName, columnOrdinal, taskId, title);
                log.Info($"Task title updated: {taskId}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to update task title: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Updates the description of the task with the specified ID in the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column containing the task.</param>
        /// <param name="taskId">The ID of the task to be updated.</param>
        /// <param name="description">The new description for the task.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            try
            {
                _taskFacade.UpdateDescription(email, boardName, columnOrdinal, taskId, description);
                log.Info($"Task description updated: {taskId}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to update task description: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Advances the task with the specified ID from its current column to the next column on the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column containing the task.</param>
        /// <param name="taskId">The ID of the task to be advanced.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {
            try
            {
                _taskFacade.AdvanceTask(email, boardName, columnOrdinal, taskId);
                log.Info($"Task advanced: {taskId}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to advance task: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Assigns a task to a user
        /// </summary>
        /// <param name="email">Email of the user. Must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column number. The first column is 0, the number increases by 1 for each column</param>
        /// <param name="taskID">The task to be updated identified a task ID</param>        
        /// <param name="emailAssignee">Email of the asignee user</param>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            try
            {
                _taskFacade.AssignTask(email, boardName, columnOrdinal, taskID, emailAssignee);
                log.Info($"Task assigned to: {emailAssignee}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to assign task: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        ///<summary>Deletes all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string DeleteData()
        {
            try
            {
                _taskFacade.DeleteData();
                log.Info($"Data has deleted successfuly");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to delete data: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        ///<summary>Loads all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> When starting the system via the GradingService - do not load the data automatically, only through this method. 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string LoadData()
        {
            try
            {
                _taskFacade.LoadData();
                log.Info($"Data has been loaded successfuly");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to load data: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }
    }
}
