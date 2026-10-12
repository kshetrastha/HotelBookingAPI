using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateMealPlan
{
    public class UpdateMealPlanCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public List<RateMealPlanModel> MealPlan { get; set; }
    }
}
