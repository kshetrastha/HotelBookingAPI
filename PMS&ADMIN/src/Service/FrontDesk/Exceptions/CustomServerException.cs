using System.Net;

namespace FrontDesk.Exceptions;
public class CustomServerException : CustomException
{
    public CustomServerException(string message) : base(message, null, HttpStatusCode.InternalServerError)
    {

    }
}
