namespace hotelBooking.Application.Features.HotelRates.Command.CreateRate.Model
{
    public class RateCreateModel
    {
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
    }
}
