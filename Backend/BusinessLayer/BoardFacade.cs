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
    internal class BoardFacade
    {
        private readonly Dictionary<string, List<BoardBL>> _boardsByUser;
        private readonly Dictionary<int, BoardBL> _boardsByID;
        internal UserFacade _userFacade;
        private int boardsID;

        internal BoardFacade(UserFacade userFacade)
        {
            _userFacade = userFacade ?? throw new ArgumentNullException(nameof(userFacade));
            this._boardsByUser = new Dictionary<string, List<BoardBL>>();
            this._boardsByID = new Dictionary<int, BoardBL>();
            this.boardsID = 0;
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
                    if (_boardsByUser.ContainsKey(email))
                    {
                        if (_boardsByUser[email].Exists(b => b.Name == boardName))
                        {
                            throw new Exception("Board name already exists");
                        }
                        BoardBL board = new BoardBL(boardName, boardsID, email);
                        board.AddMember(email);
                        _boardsByUser[email].Add(board);
                        _boardsByID[board.BoardID] = board;
                        boardsID++;
                    }
                    else
                    {
                        List<BoardBL> list = new List<BoardBL>();
                        BoardBL board = new BoardBL(boardName, boardsID, email);
                        board.AddMember(email);
                        list.Add(board);
                        _boardsByUser[email] = list;
                        _boardsByID[board.BoardID] = board;
                        boardsID++;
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
                if (board.Owner != email)
                {
                    throw new Exception($"Only the owner can delete the board: {boardName}");
                }
                _boardsByUser[email].Remove(board);
                _boardsByID.Remove(board.BoardID);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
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
                foreach (BoardBL b in _boardsByUser[email])
                {
                    foreach (TaskBL t in b.InProgressTasks)
                    {
                        if(t.EmailAssignee == email)
                        {
                            output.Add(t);
                        }                        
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
            if (_boardsByUser.ContainsKey(email))
            {
                foreach (BoardBL b in _boardsByUser[email])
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

        internal List<BoardBL> GetUserBoards(string email)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                if (_boardsByUser.ContainsKey(email))
                {
                    return _boardsByUser[email];                
                }
                throw new Exception("You don't have any boards");
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal string GetBoardName(int boardId)
        {
            if(boardId.Equals(null))
            {
                throw new ArgumentNullException("boardID is null");
            }
            if (_boardsByID.ContainsKey(boardId))
            {
                return _boardsByID[boardId].Name;                
            }
            throw new Exception("Invalid boardID");
        }

        internal void TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            if (_userFacade.GetUser(currentOwnerEmail).IsLoggedIn)
            {
                UserBL newOwner = _userFacade.GetUser(newOwnerEmail);                
                BoardBL board = GetBoard(currentOwnerEmail, boardName);
                board.Owner = newOwnerEmail;
                board.RemoveMember(currentOwnerEmail);
                _boardsByUser[currentOwnerEmail].Remove(board);
                _boardsByUser[newOwnerEmail].Add(board);
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void JoinBoard(string email, int boardID)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                if (_boardsByID.ContainsKey(boardID))
                {
                    BoardBL board = _boardsByID[boardID];
                    if (board.Members.Contains(email))
                    {
                        throw new Exception("You are already member");
                    }
                    else
                    {
                        board.Members.Add(email);
                    }
                }
                throw new Exception("Board is not found");
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }

        internal void LeaveBoard(string email, int boardID)
        {
            if (_userFacade.GetUser(email).IsLoggedIn)
            {
                if (_boardsByID.ContainsKey(boardID))
                {
                    BoardBL board = _boardsByID[boardID];
                    if (!board.Members.Contains(email))
                    {
                        throw new Exception("You are not in this board");
                    }
                    if (board.Owner == email)
                    {
                        throw new Exception($"A board owner cannot leave the board");
                    }
                    board.Members.Remove(email);
                }
                throw new Exception("Board is not found");
            }
            else
            {
                throw new Exception("Please sign in");
            }
        }
    }
}
