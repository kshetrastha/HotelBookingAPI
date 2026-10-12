using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateClientType
{
    public class CreateClientTypeCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {
    }
}
