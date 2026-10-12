using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreateBeddingType
{
    public class CreateBeddingTypeCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
