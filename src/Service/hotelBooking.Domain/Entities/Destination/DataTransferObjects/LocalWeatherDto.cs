namespace hotelBooking.Domain.Entities.Destination.DataTransferObjects
{
    public class LocalWeatherDto
    {
        public Guid Id { get; set; }
        public int StartMonth { get; set; }
        public int StartTemp { get; set; }
        public int EndMonth { get; set; }
        public int EndTemp { get; set; }
        public Guid PopularDestiationId { get; set; }
    }
}
