namespace hotelBooking.Domain.Entities.Region.DataTransferObjects
{
    public class CityDetailDto
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public string State { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
    }
}
