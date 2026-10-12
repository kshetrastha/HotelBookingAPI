using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRate.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan
{
    public class UpdateRatePlanCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public List<RateUpdateModel> RateList { get; set; }
    }
}
