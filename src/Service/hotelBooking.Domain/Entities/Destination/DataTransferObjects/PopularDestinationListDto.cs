namespace hotelBooking.Domain.Entities.Destination.DataTransferObjects
{
    public class PopularDestinationListDto
    {
        public Guid Id { get; set; }
        public int CountryId { get; set; }
        public string? Country { get; set; }
        public int StateId { get; set; }
        public string? State { get; set; }
        public string Description { get; set; }
        public string ImageURL { get; set; }
        public bool IsActive { get; set; }
    }
}
