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
    internal class BoardFacade
    {
        private readonly Dictionary<string, List<BoardBL>> _boardsByUser;
        private readonly Dictionary<int, BoardBL> _boardsByID;
        internal UserFacade _userFacade;
        private int boardsID;
        private BoardController _boardController;
        private MemberController _memberController;

        internal BoardFacade(UserFacade userFacade)
        {
            this._userFacade = userFacade ?? throw new ArgumentNullException(nameof(userFacade));
            this._boardsByUser = new Dictionary<string, List<BoardBL>>();
            this._boardsByID = new Dictionary<int, BoardBL>();
            this.boardsID = 0;
            this._boardController = new BoardController();
            this._memberController = new MemberController();
        }

        internal void CreateBoard(string email, string boardName)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);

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
            _memberController.Insert(new MemberDAO(email, boardsID));
        }

        internal void DeleteBoard(string email, string boardName)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);

            BoardBL board = GetBoard(email, boardName);
            if (board.Owner != email)
            {
                throw new Exception($"Only the owner can delete the board: {boardName}");
            }
            _boardsByUser[email].Remove(board);
            _boardsByID.Remove(board.BoardID);
            _boardController.Delete(board.BoardID);
            _memberController.Delete(email, board.BoardID);
        }

        internal void LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);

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
                    board.boardDAO.BacklogLimit = limit;
                    break;
                case 1:
                    board.InProgressLimit = limit;
                    board.boardDAO.InProgressLimit = limit;
                    break;
                case 2:
                    board.DoneLimit = limit;
                    board.boardDAO.DoneLimit = limit;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(columnOrdinal), "Invalid column ordinal");
            }
        }

        internal int GetColumnLimit(string email, string boardName, int columnOrdinal)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);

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

        internal string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            CheckProperInput(email, boardName);
            CheckLogin(email);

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

        internal List<TaskBL> InProgressTasks(string email)
        {
            CheckProperInput(email);
            CheckLogin(email);

            List<TaskBL> output = new List<TaskBL>();
            foreach (KeyValuePair<int, BoardBL> element in _boardsByID)
            {
                foreach (TaskBL t in element.Value.InProgressTasks)
                {
                    if (t.EmailAssignee == email)
                    {
                        output.Add(t);
                    }
                }
            }
            return output;
        }

        internal BoardBL GetBoard(string email, string boardName)
        {
            CheckProperInput(email, boardName);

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
            CheckProperInput(email, boardName);
            CheckLogin(email);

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

        internal List<int> GetUserBoards(string email)
        {
            CheckProperInput(email);
            CheckLogin(email);

            List<int> ID = new List<int>();
            foreach (BoardBL board in _boardsByID.Values)
            {
                if (board.Owner == email || board.Members.Contains(email))
                {
                    ID.Add(board.BoardID);
                }
            }
            return ID;
        }

        internal string GetBoardName(int boardId)
        {
            if (boardId.Equals(null)) { throw new ArgumentNullException("Invalid boardID"); }

            if (_boardsByID.ContainsKey(boardId))
            {
                return _boardsByID[boardId].Name;
            }
            throw new Exception("Invalid boardID");
        }

        internal void TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            CheckProperInput(currentOwnerEmail, newOwnerEmail, boardName);
            CheckLogin(currentOwnerEmail);

            UserBL newOwner = _userFacade.GetUser(newOwnerEmail);
            BoardBL board = GetBoard(currentOwnerEmail, boardName);
            if (!board.Members.Contains(newOwnerEmail))
            {
                throw new Exception("New owner must be a member first");
            }
            board.Owner = newOwnerEmail;
            board.boardDAO.Owner = newOwnerEmail;
            _boardsByUser[currentOwnerEmail].Remove(board);
            if (!_boardsByUser.ContainsKey(newOwnerEmail))
            {
                _boardsByUser[newOwnerEmail] = new List<BoardBL>();
            }
            _boardsByUser[newOwnerEmail].Add(board);
        }

        internal void JoinBoard(string email, int boardID)
        {
            CheckProperInput(email);
            CheckLogin(email);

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
                    _memberController.Insert(new MemberDAO(email, boardID));
                }
            }
            else
            {
                throw new Exception("Board is not found");
            }
        }

        internal void LeaveBoard(string email, int boardID)
        {
            CheckProperInput(email);
            CheckLogin(email);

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
                _memberController.Delete(email, boardID);
                foreach (TaskBL t in board.BacklogTasks)
                {
                    if (t.EmailAssignee == email) { t.EmailAssignee = null; }
                }
                foreach (TaskBL t in board.InProgressTasks)
                {
                    if (t.EmailAssignee == email) { t.EmailAssignee = null; }
                }
                foreach (TaskBL t in board.DoneTasks)
                {
                    if (t.EmailAssignee == email) { t.EmailAssignee = null; }
                }
            }
            else
            {
                throw new Exception("Board is not found");
            }
        }

        internal List<MemberDAO> GetMembers(int boardID)
        {
            if (_boardsByID.ContainsKey(boardID))
            {
                return _memberController.SelectAllMembers().Where(member => member.BoardID == boardID).ToList();
            }
            throw new Exception("Board not found");
        }

        internal void DeleteData()
        {
            _boardController.DeleteData();
            _memberController.DeleteData();
        }

        internal void LoadData()
        {
            List<BoardDAO> boardsFromDB = _boardController.SelectAllBoards();
            foreach (BoardDAO boardDAO in boardsFromDB)
            {
                BoardBL board = new BoardBL(boardDAO.Name, boardDAO.BacklogLimit, boardDAO.InProgressLimit, boardDAO.DoneLimit, boardDAO.BoardID, boardDAO.Owner)
                {
                    BacklogLimit = boardDAO.BacklogLimit,
                    InProgressLimit = boardDAO.InProgressLimit,
                    DoneLimit = boardDAO.DoneLimit
                };
                board.DeserializeTasks(boardDAO.TasksJson);
                if (!_boardsByUser.ContainsKey(boardDAO.Owner))
                {
                    _boardsByUser[boardDAO.Owner] = new List<BoardBL>();
                }
                _boardsByUser[boardDAO.Owner].Add(board);
                _boardsByID[board.BoardID] = board;
            }

            List<MemberDAO> membersFromDB = _memberController.SelectAllMembers();
            foreach (MemberDAO memberDAO in membersFromDB)
            {
                if (_boardsByID.ContainsKey(memberDAO.BoardID))
                {
                    BoardBL board = _boardsByID[memberDAO.BoardID];
                    board.Members.Add(memberDAO.Email);
                }
            }

            if (boardsFromDB.Count > 0)
            {
                boardsID = boardsFromDB.Max(board => board.BoardID) + 1;
            }
            else
            {
                boardsID = 0;
            }
        }

        private void CheckLogin(string email)
        {
            if (!_userFacade.GetUser(email).IsLoggedIn)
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
    }
}