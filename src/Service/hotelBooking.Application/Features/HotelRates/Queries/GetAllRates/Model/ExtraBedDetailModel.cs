namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model
{
    public class ExtraBedDetailModel
    {
        public Guid ExtraBedId { get; set; }
        public bool IsIncluded { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public string MealType { get; set; }
        public List<ExtraBedChildDetailModel> ChildExtraBed { get; set; } = new();
    }

    public class ExtraBedChildDetailModel
    {
        public Guid ChildEBId { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
        public decimal? ChCharge { get; set; }
        public decimal? ChMarkup { get; set; }
        public bool ChIsMarkupPercentage { get; set; }
        public string ChildText { get; set; }
    }
}
