using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateHotelChain
{
    public class CreateHotelChainCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {

    }
}
