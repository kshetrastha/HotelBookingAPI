using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeletePhotoCategory
{
    public class DeletePhotoCategoryCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
