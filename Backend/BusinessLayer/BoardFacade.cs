using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer
{
    internal class BoardFacade
    {
        private readonly Dictionary<string, List<BoardBL>> _boards;
        internal UserFacade _userFacade;

        internal BoardFacade(UserFacade userFacade)
        {
            _userFacade = userFacade ?? throw new ArgumentNullException(nameof(userFacade));
            this._boards = new Dictionary<string, List<BoardBL>>();
        }

        internal void CreateBoard(string email, string boardName)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                if (boardName == null || boardName == "")
                {
                    throw new Exception("Please insert a board name");
                }
                else
                {
                    if (_boards.ContainsKey(email))
                    {
                        if (_boards[email].Exists(b => b.Name == boardName))
                        {
                            throw new Exception("Board name already exists");
                        }
                        _boards[email].Add(new BoardBL(boardName));
                    }
                    else
                    {
                        List<BoardBL> list = new List<BoardBL>();
                        BoardBL board = new BoardBL(boardName);
                        list.Add(board);
                        _boards[email] = list;
                    }
                }
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void DeleteBoard(string email, string boardName)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                BoardBL board = GetBoard(email, boardName);
                _boards[email].Remove(board);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        public void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                if (limit < 0)
                {
                    if (limit != -1)
                        throw new Exception("Invalid limit value");
                }

                BoardBL board = GetBoard(email, boardName);
                switch (columnOrdinal)
                {
                    case 0:
                        board.BacklogLimit = limit;
                        break;
                    case 1:
                        board.InProgressLimit = limit;
                        break;
                    case 2:
                        board.DoneLimit = limit;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Invalid column ordinal");
                }
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal int GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                BoardBL board = GetBoard(email, boardName);
                switch (columnOrdinal)
                {
                    case 0:
                        return board.BacklogLimit;
                    case 1:
                        return board.InProgressLimit;
                    case 2:
                        return board.DoneLimit;
                    default:
                        throw new Exception("Invalid column ordinal");
                }
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                BoardBL board = GetBoard(email, boardName);
                switch (columnOrdinal)
                {
                    case 0:
                        return "Backlog";
                    case 1:
                        return "In Progress";
                    case 2:
                        return "Done";
                    default:
                        throw new Exception("Invalid column ordinal");
                }
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal List<TaskBL> InProgressTasks(string email)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                List<TaskBL> output = new List<TaskBL>();
                foreach (BoardBL b in _boards[email])
                {
                    foreach (TaskBL t in b.InProgressTasks)
                    {
                        output.Add(t);
                    }
                }
                return output;
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal BoardBL GetBoard(string email, string boardName)
        {
            if (_boards.ContainsKey(email))
            {
                foreach (BoardBL b in _boards[email])
                {
                    if (b.Name == boardName)
                    {
                        return b;
                    }
                }
                throw new Exception("Board not found, try different board name");    
            }
            throw new Exception("You don't have any boards");
        }

        internal List<TaskBL> GetColumn(string email, string boardName, int columnOrdinal)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                BoardBL board = GetBoard(email, boardName);
                switch (columnOrdinal)
                {
                    case 0:
                        return board.BacklogTasks;
                    case 1:
                        return board.InProgressTasks;
                    case 2:
                        return board.DoneTasks;
                    default:
                        throw new Exception("Invalid column index");
                }
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }
    }
}
