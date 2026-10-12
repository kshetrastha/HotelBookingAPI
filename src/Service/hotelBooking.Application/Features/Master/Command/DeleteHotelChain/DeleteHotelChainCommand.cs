using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteHotelChain
{
    public class DeleteHotelChainCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
