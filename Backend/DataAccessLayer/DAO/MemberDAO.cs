using System;

namespace IntroSE.Kanban.Backend.DataAccessLayer.DAO
{
    internal class MemberDAO
    {
        private string email;
        private int boardID;

        internal string Email
        {
            get => email;
            set
            {
                email = value;
                if (isPersistent) MemberController.Update(email, EmailColumnName, email);
            }
        }

        internal int BoardID
        {
            get => boardID;
            set
            {
                boardID = value;
                if (isPersistent) MemberController.Update(email, BoardIDColumnName, boardID.ToString());
            }
        }

        internal MemberController MemberController { get; set; }
        internal string EmailColumnName = "email";
        internal string BoardIDColumnName = "boardID";
        private bool isPersistent = false;

        internal MemberDAO(string email, int boardID)
        {
            Email = email;
            BoardID = boardID;
            MemberController = new MemberController();
        }

        internal void Persist()
        {
            MemberController.Insert(this);
            isPersistent = true;
        }
    }
}
