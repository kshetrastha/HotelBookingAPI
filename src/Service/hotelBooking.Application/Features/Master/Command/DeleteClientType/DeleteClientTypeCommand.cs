using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteClientType
{
    public class DeleteClientTypeCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }
}
