namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class UpdateExtraBedModel
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public string BeddingRoomTypeMatrixIdList { get; set; }
        public Guid RatePlanId { get; set; }
        public string MealTypeIds { get; set; }
        public List<RateEBConfigModel> EBConfig { get; set; }
    }
}
