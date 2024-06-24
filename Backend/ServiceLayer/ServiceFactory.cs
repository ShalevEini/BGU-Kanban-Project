using IntroSE.Kanban.Backend.BusinessLayer;
using log4net.Repository.Hierarchy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ServiceFactory
    {
        public BoardService boardService;
        public UserService userService;
        public TaskService taskService;
        public ServiceFactory()
        {
            userService = new UserService();
            boardService = new BoardService(userService);
            taskService = new TaskService(boardService);
        }
    }
}
