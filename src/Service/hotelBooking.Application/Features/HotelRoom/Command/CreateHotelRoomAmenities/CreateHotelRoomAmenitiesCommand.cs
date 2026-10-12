using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomAmenities
{
    public class CreateHotelRoomAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public required List<HotelRoomAmenitiesCreateModal> RoomAmenitiesList { get; set; }
    }
}
