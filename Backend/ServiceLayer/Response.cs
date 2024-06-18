using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class Response
    {
        public string? ErrorMessage { get; set; }
        public object? ReturnValue { get; set; }

        //public bool isError { get => ErrorMessage != null; }
        public Response() 
        {

        }

        public Response(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }

        public Response(string? errorMessage = null, object? returnValue = null)
        {
            ErrorMessage = errorMessage;
            ReturnValue = returnValue;
        }
    }
}
