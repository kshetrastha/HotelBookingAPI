using Application.Middleware;
using System.Net;

namespace Application.Exceptions
{
    public class CustomServerException : CustomException
    {
        public CustomServerException(string message) : base(message, null, HttpStatusCode.InternalServerError)
        {

        }
    }
}
