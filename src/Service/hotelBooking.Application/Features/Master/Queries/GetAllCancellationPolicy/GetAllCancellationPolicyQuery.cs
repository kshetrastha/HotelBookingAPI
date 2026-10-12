using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetAllCancellationPolicy
{
    public class GetAllCancellationPolicyQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
    }
}
