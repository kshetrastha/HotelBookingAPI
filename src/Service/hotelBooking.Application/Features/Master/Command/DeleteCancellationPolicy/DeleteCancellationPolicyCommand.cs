using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteCancellationPolicy
{
    public class DeleteCancellationPolicyCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
