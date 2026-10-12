namespace hotelBooking.Shared.TravelPrologueModel
{
    public class InternalHotelListModel
    {
        public Guid HotelSupplierSettingsId { get; set; }
        public List<InternalHotelDto> InternalHotels { get; set; } = new List<InternalHotelDto>();
    }
    public class InternalHotelDto
    {
        public string? HotelName { get; set; }
        public string TpHotelId { get; set; } = null!;
        public string? HotelBedId { get; set; }
    }
}
