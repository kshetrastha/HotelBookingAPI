using Application.Middleware;
using System.Net;

namespace Application.Exceptions
{
    public class TokenExpiredException : CustomException
    {
        public TokenExpiredException(string message): base(message, null, HttpStatusCode.MethodNotAllowed)
        {

        }
    }
}
