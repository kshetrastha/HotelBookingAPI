using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetAssignedHotel
{
    public class GetAssignedHotelQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public Guid userId { get; set; }
    }
}
