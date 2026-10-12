using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateHotelChain
{
    public class UpdateHotelChainCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {

    }
}
