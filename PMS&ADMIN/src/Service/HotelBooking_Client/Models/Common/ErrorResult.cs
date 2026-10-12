namespace HotelBooking_Client.Models.Common
{
    public class ErrorResult
    {
        public string? Title { get; set; }
        public string? Detail { get; set; }
        public List<string>? Errors { get; private set; }
        public int? Status { get; set; }
        public int ErrorCode { get; set; }
    }
}
