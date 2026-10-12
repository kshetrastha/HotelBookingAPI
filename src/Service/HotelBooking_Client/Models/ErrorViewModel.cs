using System.Net;

namespace HotelBooking_Client.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public string? Message { get; set; }
        public HttpStatusCode StatusCode { get; set; }
    }
}
