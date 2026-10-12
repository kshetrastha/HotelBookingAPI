namespace hotelBooking.Shared.TravelPrologueModel
{
    public class CancelBookingRequest
    {
        public string BookingRef { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public string? SubToken { get; set; }
    }
    public class CancelBookingResponse
    {
        public string CancellationNumber { get; set; }
        public string message { get; set; }
        public bool status { get; set; }
        public string? reversal_response { get; set; }
    }
}
