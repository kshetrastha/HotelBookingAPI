using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList
{
    public class UpdateRestrictionListCommand : HotelRestrictionCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> Ids { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
