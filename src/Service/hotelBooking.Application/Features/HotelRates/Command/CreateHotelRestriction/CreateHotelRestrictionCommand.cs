using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.CreateHotelRestriction
{
    public class CreateHotelRestrictionCommand : HotelRestrictionCreateModel, IRequest<ResponseModel<string>>
    {
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
