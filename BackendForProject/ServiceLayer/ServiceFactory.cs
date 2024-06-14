using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public interface ServiceFactory
    {
        BoardService CreateBoardService();
        UserService CreateUserService();
        TaskService CreateTaskService();
    }
}
