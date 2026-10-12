using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankDropdown
{
    public class EBankDropdownQuery : IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public string? Keyword { get; set; }
    }
}
