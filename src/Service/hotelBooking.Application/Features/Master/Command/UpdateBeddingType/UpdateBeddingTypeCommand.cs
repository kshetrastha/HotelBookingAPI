using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateBeddingType
{
    public class UpdateBeddingTypeCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {
    }
}
