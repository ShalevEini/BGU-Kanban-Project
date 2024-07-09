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
        private string owner;
        private string tasksJson;

        internal int BoardID
        {
            get => boardID;
            set
            {
                boardID = value;
                if(isPersistent) BoardController.Update(boardID, BoardNameColumnName, boardID);
            }
        }
        internal string Name
        {
            get => name;
            set
            {
                name = value;
                if (isPersistent) BoardController.Update(boardID, BoardNameColumnName, name);
            }
        }

        internal int BacklogLimit
        {
            get => backlogLimit;
            set
            {
                backlogLimit = value;
                if (isPersistent) BoardController.Update(boardID, BoardBacklogLimitColumnName, backlogLimit);
            }
        }

        internal int InProgressLimit
        {
            get => inProgressLimit;
            set
            {
                inProgressLimit = value;
                if (isPersistent) BoardController.Update(boardID, BoardInProgressLimitColumnName, inProgressLimit);
            }
        }

        internal int DoneLimit
        {
            get => doneLimit;
            set
            {
                doneLimit = value;
                if (isPersistent) BoardController.Update(boardID, BoardDoneLimitColumnName, doneLimit);
            }
        }

        internal string Owner
        {
            get => owner;
            set
            {
                owner = value;
                if (isPersistent) BoardController.Update(boardID, BoardOwnerColumnName, owner);
            }
        }

        internal string TasksJson
        {
            get => tasksJson;
            set
            {
                tasksJson = value;
                if (isPersistent) BoardController.Update(boardID, TasksJsonColumnName, tasksJson);
            }
        }

        internal BoardController BoardController { get; set; }
        internal string BoardNameColumnName = "name";
        internal string BoardBacklogLimitColumnName = "backlogLimit";
        internal string BoardInProgressLimitColumnName = "inProgressLimit";
        internal string BoardDoneLimitColumnName = "doneLimit";
        internal string BoardBoardIDColumnName = "boardID";
        internal string BoardOwnerColumnName = "owner";
        internal string TasksJsonColumnName = "tasksJson";
        private bool isPersistent = false;
        internal BoardDAO(string name, int backlogLimit, int inProgressLimit, int doneLimit, int boardID, string owner, string tasksJson)
        {
            Name = name;
            BacklogLimit = backlogLimit;
            InProgressLimit = inProgressLimit;
            DoneLimit = doneLimit;
            BoardID = boardID;
            Owner = owner;
            TasksJson = tasksJson;
            BoardController = new BoardController();
        }

        internal void persist()
        {
            BoardController.Insert(this);
            isPersistent = true;
        }
    }
}