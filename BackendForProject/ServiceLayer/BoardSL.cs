using Backend.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class BoardSL
    {
        private readonly BoardFacade _boardFacade;

        public BoardSL()
        {
            _boardFacade = new BoardFacade();
        }

        public void CreateBoard(string name)
        {
            _boardFacade.CreateBoard(name);
        }

        public void DeleteBoard(string name)
        {
            _boardFacade.DeleteBoard(name);
        }
    }
}
