using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdatePhotoCategory
{
    public class UpdatePhotoCategoryCommand : MasterUpdateModel ,IRequest<ResponseModel<string>>
    {
    }
}
