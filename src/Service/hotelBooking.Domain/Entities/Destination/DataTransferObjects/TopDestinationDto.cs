namespace hotelBooking.Domain.Entities.Destination.DataTransferObjects
{
    public class TopDestinationDto
    {
        public Guid HotelDetailsId { get; set; }
        public string HotelName { get; set; }
        public string City { get; set; }
        public string FileURL { get; set; }
    }
}
