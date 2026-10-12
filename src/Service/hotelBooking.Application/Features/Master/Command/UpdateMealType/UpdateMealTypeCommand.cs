using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateMealType
{
    public class UpdateMealTypeCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {

    }
}
