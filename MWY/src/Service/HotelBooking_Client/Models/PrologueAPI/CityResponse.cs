namespace HotelBooking_Client.Models.PrologueAPI
{

    public class PrologueCityResponse
    {
        public PrologueCity[]? Cities { get; set; }
        public bool IsSuccess { get; set; }
        public object? Error { get; set; }
    }

    public class PrologueCity
    {
        public int CityId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
    }

}
