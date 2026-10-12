using System.Net;

namespace hotelBooking.Application.Exceptions
{
    public class UnauthorizedException : CustomException
    {
        public string Error { get; set; }
        public string Description { get; set; }
        public UnauthorizedException(string error = default!, string description = default!) : base(error, statusCode: HttpStatusCode.Unauthorized)
        {
            Error = error;
            Description = description;
        }
    }
}
