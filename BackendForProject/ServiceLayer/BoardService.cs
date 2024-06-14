using BackendForProject.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class BoardService
    {
        BoardFacade boardFacade;

        public BoardFacade()
        {
            this.boardFacade = new BoardFacade();
        }

        public string CreateBoard(string name)
        {
            try
            {
                boardFacade.CreateBoard(name);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        public string DeleteBoard(string name)
        {
            try
            {
                boardFacade.DeleteBoard(name);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }
    }
}
