using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomFacilities
{
    public class UpdateHotelRoomFacilitiesCommand : IRequest<ResponseModel<string>>
    {
        public List<HotelRoomFacilitiesUpdateModal> FacilitiesList { get; set; }
    }
}
