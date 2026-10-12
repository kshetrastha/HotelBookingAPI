using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Common;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.UpdateProperty
{
    public class UpdatePropertyCommand : MasterUpdateModel, IRequest<ResponseModel<string>>
    {
    }
}
