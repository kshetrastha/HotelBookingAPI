using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class UpdateMealPlanModel
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public string BeddingRoomTypeMatrixIdList { get; set; }
        public List<RateMealPlanModel> MealPlan { get; set; }
    }
}
