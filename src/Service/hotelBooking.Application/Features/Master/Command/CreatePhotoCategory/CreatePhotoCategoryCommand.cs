using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.CreatePhotoCategory
{
    public class CreatePhotoCategoryCommand : MasterCreateModel,IRequest<ResponseModel<string>>
    {
    }
}
