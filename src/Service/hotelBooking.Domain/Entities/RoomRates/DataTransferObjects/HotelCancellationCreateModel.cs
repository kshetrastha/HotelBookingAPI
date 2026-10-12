namespace hotelBooking.Domain.Entities.RoomRates.DataTransferObjects
{
    public class HotelCancellationCreateModel
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int NoticeValue { get; set; }
        public int NoticeType { get; set; } //==> days or hours
        public int PenaltyType { get; set; }
        public int? NumberOfNight { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid CancellationPolicyId { get; set; }
        public Guid RatePlanId { get; set; }
        public int Priority { get; set; }
    }
}
