namespace HotelBooking_Client.Models.Utilities
{
    public class AvailableLocationDto
    {
        public string? CityName { get; set; }
        public Guid? HotelId { get; set; }
        public string Name { get; set; }
        public bool IsSearched { get; set; } = false;
        public string? TpHotelId { get; set; }

    }
}
