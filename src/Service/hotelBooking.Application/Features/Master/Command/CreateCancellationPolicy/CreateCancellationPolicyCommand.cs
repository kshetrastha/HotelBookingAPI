using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateCancellationPolicy
{
    public class CreateCancellationPolicyCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {

    }
}
