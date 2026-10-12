using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteProperty
{
    public class DeletePropertyCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
