using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateClientType
{
    public class UpdateClientTypeCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {

    }
}
