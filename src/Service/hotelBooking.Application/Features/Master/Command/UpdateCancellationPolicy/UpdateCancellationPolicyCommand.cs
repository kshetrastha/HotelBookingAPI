using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateCancellationPolicy
{
    public class UpdateCancellationPolicyCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
