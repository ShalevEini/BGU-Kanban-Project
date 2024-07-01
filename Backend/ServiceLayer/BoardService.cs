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
    public class BoardService
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(BoardService));
        internal readonly BoardFacade _boardFacade;
        private UserService _userService;

        public BoardService(UserService userService)
        {
            _userService = userService;
            _boardFacade = new BoardFacade(_userService._userFacade);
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
    }
}
