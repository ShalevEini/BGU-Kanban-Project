using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAO
{
    internal class BoardDAO
    {
        private string name;
        private int backlogLimit;
        private int inProgressLimit;
        private int doneLimit;
        private int boardID;

        public int BoardID
        {
            get => boardID;
            set
            {
                boardID = value;
                BoardController.Update(boardID, BoardNameColumnName, boardID);
            }
        }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                BoardController.Update(boardID, BoardNameColumnName, name);
            }
        }

        public int BacklogLimit
        {
            get => backlogLimit;
            set
            {
                backlogLimit = value;
                BoardController.Update(boardID, BoardBacklogLimitColumnName, backlogLimit);
            }
        }

        public int InProgressLimit
        {
            get => inProgressLimit;
            set
            {
                inProgressLimit = value;
                BoardController.Update(boardID, BoardInProgressLimitColumnName, inProgressLimit);
            }
        }

        public int DoneLimit
        {
            get => doneLimit;
            set
            {
                doneLimit = value;
                BoardController.Update(boardID, BoardDoneLimitColumnName, doneLimit);
            }
        }

        public BoardController BoardController { get; set; }
        public string BoardNameColumnName = "name";
        public string BoardBacklogLimitColumnName = "backlogLimit";
        public string BoardInProgressLimitColumnName = "inProgressLimit";
        public string BoardDoneLimitColumnName = "doneLimit";
        public string BoardBoardIDColumnName = "boardID";
        private bool isPersistent = false;
        public BoardDAO(string name, int backlogLimit, int inProgressLimit, int doneLimit, int boardID)
        {
            Name = name;
            BacklogLimit = backlogLimit;
            InProgressLimit = inProgressLimit;
            DoneLimit = doneLimit;
            BoardID = boardID;
            BoardController = new BoardController();
        }

        public void persist()
        {
            BoardController.Insert(this);
            isPersistent = true;
        }
    }
}
