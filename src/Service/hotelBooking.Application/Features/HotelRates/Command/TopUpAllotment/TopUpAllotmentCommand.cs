using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.TopUpAllotment
{
    public class TopUpAllotmentCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int SharedAllotment { get; set; }
        public List<UpdateAllotmentModel> AllotmentList { get; set; }
    }
}
