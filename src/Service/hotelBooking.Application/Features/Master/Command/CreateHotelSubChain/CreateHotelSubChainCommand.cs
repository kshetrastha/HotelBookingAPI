using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateHotelSubChain
{
    public class CreateHotelSubChainCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {

    }
}
