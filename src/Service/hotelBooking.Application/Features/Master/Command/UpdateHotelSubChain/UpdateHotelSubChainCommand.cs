using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateHotelSubChain
{
    public class UpdateHotelSubChainCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {
    }
}
