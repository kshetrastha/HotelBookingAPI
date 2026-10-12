using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyDetail
{
    public class GetCancellationPolicyDetailQuery : IRequest<ResponseModel<CancellationPolicyDto>>
    {
        public Guid Id { get; set; }
    }
}
