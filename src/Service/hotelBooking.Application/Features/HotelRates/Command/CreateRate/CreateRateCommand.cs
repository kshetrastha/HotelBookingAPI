using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRates.Command.CreateRate.Model;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateRate
{
    public class CreateRateCommand : IRequest<ResponseModel<string>>
    {
        public List<RateCreateModel> RateList { get; set; }
    }
}
