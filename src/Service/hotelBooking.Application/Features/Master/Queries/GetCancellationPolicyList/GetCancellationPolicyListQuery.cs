using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList
{
    public class GetCancellationPolicyListQuery : PaginationModel, IRequest<ResponseModel<CancellationPolicyPaginationDto>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
