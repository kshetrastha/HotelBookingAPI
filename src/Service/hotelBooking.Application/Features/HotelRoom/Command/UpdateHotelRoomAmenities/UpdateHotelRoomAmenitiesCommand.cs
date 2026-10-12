using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateHotelRoomAmenities
{
    public class UpdateHotelRoomAmenitiesCommand : IRequest<ResponseModel<string>>
    {
        public List<HotelRoomAmenitiesUpdateModal> AmenitiesList { get; set; }
    }
}
