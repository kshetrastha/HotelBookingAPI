using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteHotelSubChain
{
    public class DeleteHotelSubChainCommand : IRequest<ResponseModel<string>>
    {
        public required Guid Id { get; set; }
    }
}
