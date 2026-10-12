using HotelBooking_Client.Middleware;
using System.Net;

namespace HotelBooking_Client.Exceptions
{
    public class CustomServerException : CustomException
    {
        public CustomServerException(string message) : base(message, null, HttpStatusCode.InternalServerError)
        {

        }
    }

    public class PrologueApiException : Exception
    {
        public HttpStatusCode? StatusCode { get; }
        public string? ResponseContent { get; }

        public PrologueApiException(
            string message,
            HttpStatusCode? statusCode = null,
            string? responseContent = null,
            Exception? innerException = null)
            : base(message, innerException)
        {
            StatusCode = statusCode;
            ResponseContent = responseContent;
        }
    }

}
