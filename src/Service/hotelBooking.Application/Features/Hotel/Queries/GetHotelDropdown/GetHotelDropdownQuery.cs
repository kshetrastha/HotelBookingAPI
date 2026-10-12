using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelDropdown
{
    public class GetHotelDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public string? Keyword { get; set; }
    }
}
