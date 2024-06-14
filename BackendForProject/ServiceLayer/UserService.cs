using BackendForProject.BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backend.ServiceLayer
{
    public class UserService
    {
        UserFacade userFacade;
        public UserService() 
        {
            this.userFacade = new UserFacade();
        }
        public string Register(string email, string username, string password)
        {
            try
            {
                userFacade.Register(email, username, password);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch(Exception ex) { 
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        public string SignIn(string username, string password)
        {
            try
            {
                userFacade.SignIn(username, password);
                Response response = new Response();
                return JsonSerializer.Serialize(response);
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                return JsonSerializer.Serialize(response);
            }
        }

        public void SignOut(string username)
        {
            try
            {
                userFacade.SignOut(username);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }

        public string ChangePassword(string username,string yourPassword,string newPassword)
        {
            try
            {
                userFacade.ChangePassword(username,yourPassword,newPassword);
                Response response = new Response();
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
            catch (Exception ex)
            {
                Response response = new Response(ex.Message);
                Console.WriteLine(JsonSerializer.Serialize(response));
            }
        }

        public string GetInProgress()
        {
            return "";
        }
    }
}
