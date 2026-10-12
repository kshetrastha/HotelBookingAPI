namespace hotelBooking.Shared.TravelPrologueModel
{
    public sealed class GetCitiesRequest
    {
        public string Token { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
    }

    public sealed class HotelDetailByHotelIdRequest
    {
        public string Token { get; set; } = string.Empty;
        public string SubToken { get; set; } = string.Empty;
        public string TpHotelID { get; set; } = string.Empty;
        public string CheckIn { get; set; } = string.Empty;
        public string CheckOut { get; set; } = string.Empty;
        public string RoomFormat { get; set; } = string.Empty;
        public int Adults { get; set; }
        public int Childs { get; set; }
        public int Rooms { get; set; }
        public string PassportIssuanceCountry { get; set; } = string.Empty;
    }
}
