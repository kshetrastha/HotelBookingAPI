using HotelBooking_Client.Middleware;
using System.Net;

namespace HotelBooking_Client.Exceptions
{
    public class TokenExpiredException : CustomException
    {
        public TokenExpiredException(string message) : base(message, null, HttpStatusCode.MethodNotAllowed)
        {

        }
    }
}
