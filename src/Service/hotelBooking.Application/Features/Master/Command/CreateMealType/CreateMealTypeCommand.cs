using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateMealType
{
    public class CreateMealTypeCommand : MasterCreateModel, IRequest<ResponseModel<string>>
    {
        
    }
}
