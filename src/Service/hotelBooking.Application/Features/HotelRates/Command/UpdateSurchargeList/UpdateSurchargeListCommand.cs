using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList
{
    public class UpdateSurchargeListCommand : SurChargeCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> Ids { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
