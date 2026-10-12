namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRate.Model
{
    public class RateUpdateModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
    }
}
