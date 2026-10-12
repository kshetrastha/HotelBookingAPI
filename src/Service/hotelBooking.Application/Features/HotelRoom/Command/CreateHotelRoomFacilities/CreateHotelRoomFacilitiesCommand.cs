using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.CreateHotelRoomFacilities
{
    public class CreateHotelRoomFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public CreateHotelRoomFacilitiesCommand(List<HotelRoomFacilitiesCreateModal> roomFacilitiesList) => RoomFacilitiesList = roomFacilitiesList;

        public List<HotelRoomFacilitiesCreateModal> RoomFacilitiesList { get; set; }
    }
}
