using IntroSE.Kanban.Backend.BusinessLayer;
using log4net.Repository.Hierarchy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.Text.Json;
using System.Security.Policy;
using System.Reflection;
using log4net.Config;
using System.IO;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ServiceFactory
    {
        public UserService us;
        public BoardService bs;
        public TaskService ts;
        internal readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public ServiceFactory()
        {
            us = new UserService();
            bs = new BoardService(us);
            ts = new TaskService(bs);
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
        }
        
        ///<summary>Loads all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> When starting the system via the GradingService - do not load the data automatically, only through this method. 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string LoadData()
        {
            try
            {
                us.LoadData();
                bs.LoadData();
                ts.LoadData();

                log.Info($"Loaded all the data from all databases");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to restore data {ex}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }

        }

        ///<summary>Deletes all persisted data.
        ///<para>
        ///<b>IMPORTANT:</b> 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.
        ///</para>
        /// </summary>
        /// <returns>A JSON string representing the response. If successful, returns an empty response which indicating success; otherwise, returns an error message.</returns>
        public string DeleteData()
        {
            try
            {
                us.DeleteData();
                bs.DeleteData();
                ts.DeleteData();

                log.Info($"Deleted all data from users");
                return JsonSerializer.Serialize(new Response());
            }
            catch (Exception ex)
            {
                log.Error($"Failed to delete data {ex}");
                return JsonSerializer.Serialize(new Response(ex.Message));
            }
        }
    }
}
