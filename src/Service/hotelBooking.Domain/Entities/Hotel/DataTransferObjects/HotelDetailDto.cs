namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public int EstablishedYear { get; set; }
        public bool IsActive { get; set; }
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public string? HotelChainName { get; set; }
    }
}
