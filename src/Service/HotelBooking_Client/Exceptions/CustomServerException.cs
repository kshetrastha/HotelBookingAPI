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
}
