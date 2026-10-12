namespace hotelBooking.Domain.Entities.Region.DataTransferObjects
{
    public class StateDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? StateCode { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
    }
}
