using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateHotelRestriction
{
    public class UpdateHotelRestrictionCommand : HotelRestrictionCreateModel, IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
    }
}
