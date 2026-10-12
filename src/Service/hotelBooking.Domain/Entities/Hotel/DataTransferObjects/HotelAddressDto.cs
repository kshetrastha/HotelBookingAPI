namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelAddressDto
    {
        public Guid Id { get; set; }
        public int StateId { get; set; }
        public string Zip { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Area { get; set; }
        public string DistanceFromAirport { get; set; }
        public int CountryId { get; set; }
        public string City { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public Guid HotelDetailsId { get; set; }
        public bool IsActive { get; set; }
    }
}
