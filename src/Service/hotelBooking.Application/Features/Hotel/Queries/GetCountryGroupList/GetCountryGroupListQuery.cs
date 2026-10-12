using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList
{
    public class GetCountryGroupListQuery : PaginationModel ,IRequest<ResponseModel<CountryGroupPaginationDto>>
    {
        public Guid HotelDetailsId { get; set; }   
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
