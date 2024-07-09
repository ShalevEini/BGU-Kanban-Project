using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardService
    {
        internal readonly ILog log;
        internal readonly BoardFacade _boardFacade;
        private UserService _userService;

        public BoardService(UserService userService)
        {
            _userService = userService;
            _boardFacade = new BoardFacade(_userService._userFacade);
            this.log = _userService.log;
        }
        /// <summary>
        /// Creates a new board for the user with the specified email address and name.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="name">The name of the board to be created.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string CreateBoard(string email, string name)
        {
            try
            {
                _boardFacade.CreateBoard(email, name);
                log.Info($"Board created: {name}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to create board: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Deletes the board with the specified name for the user with the given email address.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="name">The name of the board to be deleted.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string DeleteBoard(string email, string name)
        {
            try
            {
                _boardFacade.DeleteBoard(email, name);
                log.Info($"Board deleted: {name}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to delete board: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Sets the limit for the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column (0 for Backlog, 1 for In Progress, 2 for Done).</param>
        /// <param name="limit">The limit to be set for the column.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response indicating success; otherwise, returns an error message.</returns>
        public string LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            try
            {
                _boardFacade.LimitColumn(email, boardName, columnOrdinal, limit);
                log.Info($"Backlog limit set for board {boardName}: {limit}");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to set backlog limit: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrieves the limit for the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column (0 for Backlog, 1 for In Progress, 2 for Done).</param>
        /// <returns>A JSON string representing the response. If successful, returns a response containing the column limit; otherwise, returns an error message.</returns>
        public string GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            try
            {
                int limit = _boardFacade.GetColumnLimit(email, boardName, columnOrdinal);
                log.Info($"Retrieved limit for column {columnOrdinal} in board {boardName}");
                return JsonSerializer.Serialize(new Response(null, limit));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve column limit: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrieves the name of the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column (0 for Backlog, 1 for In Progress, 2 for Done).</param>
        /// <returns>A JSON string representing the response. If successful, returns a response containing the column name; otherwise, returns an error message.</returns>
        public string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            try
            {
                string columnName = _boardFacade.GetColumnName(email, boardName, columnOrdinal);
                log.Info($"Retrieved name for column {columnOrdinal} in board {boardName}");
                return JsonSerializer.Serialize(new Response(null, columnName));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve column name: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrieves the tasks in the specified column of the board.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <param name="boardName">The name of the board.</param>
        /// <param name="columnOrdinal">The ordinal number of the column (0 for Backlog, 1 for In Progress, 2 for Done).</param>
        /// <returns>A JSON string representing the response. If successful, returns a response containing the tasks in the column; otherwise, returns an error message.</returns>
        public string GetColumn(string email, string boardName, int columnOrdinal)
        {
            try
            {
                List<TaskBL> tasksBL = _boardFacade.GetColumn(email, boardName, columnOrdinal);
                List<TaskSL> tasksSL = new List<TaskSL>();
                foreach (TaskBL t in tasksBL) 
                {
                    tasksSL.Add(new TaskSL(t)); 
                }
                log.Info($"Retrieved tasks in column {columnOrdinal} from board {boardName}");
                return JsonSerializer.Serialize(new Response(null, tasksSL.ToArray()));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve column tasks: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrieves the in-progress tasks across all boards for the user with the specified email address.
        /// </summary>
        /// <param name="email">The email address of the user.</param>
        /// <returns>A JSON string representing the response. If successful, returns a response containing the in-progress tasks; otherwise, returns an error message.</returns>
        public string InProgressTasks(string email)
        {
            try
            {
                List<TaskBL> tasksBL = _boardFacade.InProgressTasks(email);
                List<TaskSL> tasksSL = new List<TaskSL>();
                foreach (TaskBL t in tasksBL)
                {
                    tasksSL.Add(new TaskSL(t));
                }
                log.Info($"Retrieved in-progress tasks");
                return JsonSerializer.Serialize(new Response(null, tasksSL));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve in-progress tasks: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrieves the list of IDs of all user's board.
        /// </summary>
        /// <param name="email">Email of the user. Must be logged in</param>
        /// <returns>A JSON string representing the response. If successful, returns a response containing the list of IDs of all user's board; otherwise, returns an error message.</returns>
        public string GetUserBoards(string email)
        {
            try
            {
                List<int> boardsID = _boardFacade.GetUserBoards(email);
                log.Info($"Retrieved user's boards");
                return JsonSerializer.Serialize(new Response(null, boardsID));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve user's boards: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Adds a user as member to an existing board.
        /// </summary>
        /// <param name="email">The email of the user that joins the board. Must be logged in</param>
        /// <param name="boardID">The board's ID</param>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string JoinBoard(string email, int boardID)
        {
            try
            {
                _boardFacade.JoinBoard(email, boardID);
                log.Info($"You joined board");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to join board: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Removes a user from the members list of a board.
        /// </summary>
        /// <param name="email">The email of the user. Must be logged in</param>
        /// <param name="boardID">The board's ID</param>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string LeaveBoard(string email, int boardID)
        {
            try
            {
                _boardFacade.LeaveBoard(email, boardID);
                log.Info($"You left the board");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to leave board: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Retrives a board's name
        /// </summary>
        /// <param name="boardId">The board's ID</param>
        /// <returns>A JSON string representing the response. If successful, returns a response with the board's name; otherwise, returns an error message.</returns>
        public string GetBoardName(int boardId)
        {
            try
            {
                string name = _boardFacade.GetBoardName(boardId);               
                log.Info($"Retrieved board's name");
                return JsonSerializer.Serialize(new Response(null, name));
            }
            catch (Exception ex)
            {
                log.Error($"Failed to retrieve board's name: {ex.Message}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }

        /// <summary>
        /// Transfers a board ownership.
        /// </summary>
        /// <param name="currentOwnerEmail">Email of the current owner. Must be logged in</param>
        /// <param name="newOwnerEmail">Email of the new owner</param>
        /// <param name="boardName">The name of the board</param>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            try
            {
                _boardFacade.TransferOwnership(currentOwnerEmail, newOwnerEmail, boardName);
                log.Info($"Ownership has transfered successfuly");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to transfer ownership: {ex.Message}");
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
                _boardFacade.DeleteData();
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
                _boardFacade.LoadData();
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
