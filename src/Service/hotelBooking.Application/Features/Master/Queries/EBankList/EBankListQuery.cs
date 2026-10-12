using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.EBankList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.EBankList
{
    public class EBankListQuery : PaginationModel, IRequest<ResponseModel<EBankPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
