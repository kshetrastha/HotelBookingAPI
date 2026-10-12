namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RateMealPlanModel
    {
        public bool IsIncluded { get; set; }
        public int Pax { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public Guid MealTypeId { get; set; }
        public List<RateChildMealPlan> ChildMealPlan { get; set; }
        public List<Guid> BeddingRoomTypeMatrixIds { get; set; }
    }
    public class RateChildMealPlan
    {
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
        public Guid ChildConfigId { get; set; }
        public Guid? MealPlanId { get; set; }
    }
}
