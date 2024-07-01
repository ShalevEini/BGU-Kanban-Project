using IntroSE.Kanban.Backend.BusinessLayer;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardSL
    {
        public string name;
        public string owner;

        public BoardSL(string name) 
        {
            this.name = name;        
        }

        internal BoardSL(BoardBL board)
        {
            name = board.Name;
            owner = board.Owner;
        }
    }
}
