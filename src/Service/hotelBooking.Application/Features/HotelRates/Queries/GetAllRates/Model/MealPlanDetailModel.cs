namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model
{
    public class MealPlanDetailModel
    {
        public Guid MealPlanId { get; set; }
        public bool IsIncluded { get; set; }
        public int Pax { get; set; }
        public decimal? AdCharge { get; set; }
        public decimal? AdMarkup { get; set; }
        public bool AdIsMarkupPercentage { get; set; }
        public string MealType { get; set; }
        public List<MealPlanChildDetailModel> ChildMealPlan { get; set; } = new();
    }

    public class MealPlanChildDetailModel
    {
        public Guid ChildMpId { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }
        public decimal? ChCharge { get; set; }
        public decimal? ChMarkup { get; set; }
        public bool ChIsMarkupPercentage { get; set; }
        public string ChildText { get; set; }
    }
}
