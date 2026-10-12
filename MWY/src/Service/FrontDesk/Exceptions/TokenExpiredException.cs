using System.Net;

namespace FrontDesk.Exceptions;

public class TokenExpiredException : CustomException
{
    public TokenExpiredException(string message) : base(message, null, HttpStatusCode.MethodNotAllowed)
    {

    }
}
