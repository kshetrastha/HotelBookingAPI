namespace hotelBooking.Shared.ConfigurationModels
{
    public sealed class TravelPrologueSettings
    {
        public string BaseUrl { get; set; } = "https://api-dev.travelprologue.com/api/";
        public string Token { get; set; } = string.Empty;
        public string? SubToken { get; set; }
        public int TimeoutSeconds { get; set; } = 60;
        public TravelPrologueEndpoints Endpoints { get; set; } = new();
        public hotelBooking.Shared.TravelPrologueModel.TravelAffiliateSyncSettings Sync { get; set; } = new();

    }
    public sealed class TravelPrologueEndpoints
    {
        public string GetCities { get; set; } = string.Empty;
        public string GetHotels { get; set; } = string.Empty;
        public string GetHotelsContent { get; set; } = string.Empty;
        public string GetHotelRooms { get; set; } = string.Empty;
        public string GetHotelRateplans { get; set; } = string.Empty;
        public string GetHotelList { get; set; } = string.Empty;
        public string GetDetailByHotelId { get; set; } = string.Empty;
        public string GetRateRules { get; set; } = string.Empty;
        public string Book { get; set; } = string.Empty;
        public string Cancel { get; set; } = string.Empty;
        public string GetBooking { get; set; } = string.Empty;
    }
}
