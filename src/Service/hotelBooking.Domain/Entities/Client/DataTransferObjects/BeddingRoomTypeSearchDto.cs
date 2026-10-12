namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class BeddingRoomTypeSearchDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string FileURL { get; set; }
        public string ContentType { get; set; }
        public List<FacilitiesSearchDto> Facilities { get; set; }
        public List<RateList> Rates { get; set; }
    }
    public class RateList
    {
        public Guid RateplanId { get; set; }
        public double Amount { get; set; }
        public double DisplayAmount { get; set; } = 0.0;
        public string? Currency { get; set; }
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public int Allotments { get; set; }
        public List<ClientCancellationDto> CancellationList { get; set; }
    }

    public class ClientCancellationDto
    {
        public Guid CancellationId { get; set; }
        public int NoticeValue { get; set; }
        public int NoticeType { get; set; } //==> days or hours
        public int PenaltyType { get; set; }
        public int? NumberOfNight { get; set; }
        public double? PenaltyAmount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public string SelectedDays { get; set; }
        public int Priority { get; set; }
    }
}
