using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Master.Queries.GetSurChargeTypeList
{
    public class GetSurChargeTypeListQuery : PaginationModel,IRequest<ResponseModel<SurChargeTypePaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
