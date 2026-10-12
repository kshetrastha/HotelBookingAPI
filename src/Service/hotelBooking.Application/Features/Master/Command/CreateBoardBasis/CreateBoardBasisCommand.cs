using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateBoardBasis
{
    public class CreateBoardBasisCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {
    }
}
