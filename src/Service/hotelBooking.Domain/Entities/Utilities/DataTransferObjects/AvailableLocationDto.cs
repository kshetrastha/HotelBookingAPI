namespace hotelBooking.Domain.Entities.Utilities.DataTransferObjects
{
    public class AvailableLocationDto
    {
        public string? CityName { get; set; }
        public Guid? HotelId { get; set; }
        public string Name { get; set; }
        public bool IsSearched { get; set; }
        public string? TpHotelId { get; set; }
    }
}
