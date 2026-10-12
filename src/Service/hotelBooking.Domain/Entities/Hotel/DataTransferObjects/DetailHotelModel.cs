namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class DetailHotelModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? TimeZone { get; set; } = null;
        public int EstablishedYear { get; set; }
        public int? LastRenovationDate { get; set; }
        public string Telephone { get; set; } = string.Empty;
        public Guid? HotelChainId { get; set; }
        public Guid? HotelSubChainId { get; set; }
        public Guid? PropertyId { get; set; }
        public bool IsActive { get; set; }
        public string? Description { get; set; }
        public string? ImportantNotes { get; set; }
        public string? HotelStrength { get; set; }
        public string? Website { get; set; }
        public int? Star { get; set; }
    }
}
