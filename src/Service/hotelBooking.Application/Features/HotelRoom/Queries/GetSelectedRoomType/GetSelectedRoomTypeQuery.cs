using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetSelectedRoomType
{
    public class GetSelectedRoomTypeQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public Guid HotelId { get; set; }
    }
}
