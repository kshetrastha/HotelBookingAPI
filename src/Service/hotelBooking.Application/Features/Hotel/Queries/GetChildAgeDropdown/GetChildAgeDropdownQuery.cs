using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Queries.GetChildAgeDropdown
{
    public class GetChildAgeDropdownQuery :IRequest<ResponseModel<List<ParentDropdownModel>>>
    {
        public Guid HotelId { get; set; }
    }
}
