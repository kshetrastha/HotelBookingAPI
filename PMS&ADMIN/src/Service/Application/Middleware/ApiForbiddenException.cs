using System.Net;

namespace Application.Middleware
{
    public class ApiForbiddenException : CustomException
    {
        public ApiForbiddenException(string message) : base(message, null, HttpStatusCode.ServiceUnavailable)
        {
        }
    }
}
