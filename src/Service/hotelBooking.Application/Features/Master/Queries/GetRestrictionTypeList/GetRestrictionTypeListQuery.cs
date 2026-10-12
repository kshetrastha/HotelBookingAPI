using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetRestrictionTypeList
{
    public class GetRestrictionTypeListQuery : PaginationModel, IRequest<ResponseModel<RestrictionTypePaginationDto>>
    {
        public string? Keyword {  get; set; }   
        public int ActiveStatus {  get; set; }  
    }
}
