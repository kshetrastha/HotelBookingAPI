using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateMarketRestriction
{
    public class UpdateMarketRestrictionCommand : IRequest<ResponseModel<string>>
    {
        public List<MarketRestrictionDto> DataList { get; set; }
    }
}
