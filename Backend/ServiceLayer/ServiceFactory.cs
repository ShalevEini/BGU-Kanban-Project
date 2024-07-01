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
        public UserService us;
        public BoardService bs;
        public TaskService ts;
        public ServiceFactory()
        {
            us = new UserService();
            bs = new BoardService(us);
            ts = new TaskService(bs);
        }
        
        ///<summary>Loads all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> When starting the system via the GradingService - do not load the data automatically, only through this method. 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        internal string LoadData()
        {
           
        }

        ///<summary>Deletes all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        internal string DeleteData()
        {
            
        }
    }
}
