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
        private readonly Dictionary<string, List<Board>> _boards = new Dictionary<string, List<Board>>();

        internal void CreateBoard(string username, string boardName)
        {
            if (_boards.ContainsKey(username))
            {
                foreach(Board b in _boards[username])
                {
                    if (b.name == boardName)
                        throw new Exception("boardName is already exist");
                }
                _boards[username].Add(new Board(boardName));
            }
            else
            {
                List<Board> boards = new List<Board>();
                Board b = new Board(boardName);
                boards.Add(b);
                _boards.Add(username, boards);
            }
        }

        internal void DeleteBoard(string username, string boardName)
        {
            if (_boards.ContainsKey(username))
            {
                bool found = false;
                foreach (Board board in _boards[username])
                {
                    if (board.name == boardName)
                    {
                        _boards[username].Remove(board);
                        found = true;
                    }
                }
                if (!found)
                    throw new Exception("board name doesn't exist");
            }
            else
                throw new Exception("you don't have any boards");
        }

        internal void LimitBacklog(string username, string boardName, int limit)
        {

        }
    }
}
