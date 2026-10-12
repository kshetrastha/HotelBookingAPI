using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown
{
    public class GetRoomTypeDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public Guid HotelId { get; set; }
    }
}
