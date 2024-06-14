using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BackendForProject.BusinessLayer
{
    internal class BoardFacade
    {
        private readonly Dictionary<string, List<BoardBL>> _boards = new Dictionary<string, List<BoardBL>>();

        internal void CreateBoard(string username, string boardName)
        {
            if (_boards.ContainsKey(username))
            {
                foreach(BoardBL b in _boards[username])
                {
                    if (b.name == boardName)
                        throw new Exception("Board name is already exist");
                }
                _boards[username].Add(new BoardBL(boardName));
            }
            else
            {
                List<BoardBL> boards = new List<BoardBL>();
                BoardBL b = new BoardBL(boardName);
                boards.Add(b);
                _boards.Add(username, boards);
            }
        }

        internal void DeleteBoard(string username, string boardName)
        {
            if (_boards.ContainsKey(username))
            {
                bool found = false;
                foreach (BoardBL board in _boards[username])
                {
                    if (board.name == boardName)
                    {
                        _boards[username].Remove(board);
                        found = true;
                    }
                }
                if (!found)
                    throw new Exception("Board name doesn't exist");
            }
            else
                throw new Exception("You don't have any boards");
        }

        internal void LimitBacklog(string username, string boardName, int limit)
        {

        }
    }
}
