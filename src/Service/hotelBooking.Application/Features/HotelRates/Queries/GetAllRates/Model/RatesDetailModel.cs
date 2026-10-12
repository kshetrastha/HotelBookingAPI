namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model
{
    public class RatesDetailModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public string Name { get; set; }
        public Guid HotelBeddingTypeId { get; set; }
        public string HotelBeddingName { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string HotelRoomName { get; set; }
        public DateOnly Date { get; set; }
        public string Day { get; set; } = default!;
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }

        public List<MealPlanDetailModel> MealPlan { get; set; } = new();
        public List<ExtraBedDetailModel> ExtraBed { get; set; } = new();
    }
}
