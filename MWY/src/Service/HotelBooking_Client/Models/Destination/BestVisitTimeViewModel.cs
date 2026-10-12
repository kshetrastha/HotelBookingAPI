namespace HotelBooking_Client.Models.Destination
{
    public class BestVisitTimeViewModel
    {
        public Guid Id { get; set; }
        public int Month { get; set; }
        public string? Description { get; set; }
        public Guid PopularDestiationId { get; set; }
    }
}
