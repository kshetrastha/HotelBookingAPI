using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown
{
    public class GetParentHotelDropDownQuery : IRequest<ResponseModel<List<ParentDropdownModelWithSelection>>>
    {
        public string? Keyword { get; set; }
    }
}
