using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateBoardBasis
{
    public class UpdateBoardBasisCommand : MasterUpdateModel,IRequest<ResponseModel<string>>
    {
    }
}
