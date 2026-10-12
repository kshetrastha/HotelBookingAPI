using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRate.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRate
{
    public class UpdateRateCommand : RateUpdateModel, IRequest<ResponseModel<string>>
    {
        public DateOnly Date { get; set; }
    }
}
