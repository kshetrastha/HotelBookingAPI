using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Features.TravelPrologue.Sync;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    /// <summary>Kept for the existing SyncHotelDetails endpoint: re-syncs content and prices of all enabled countries.</summary>
    public class SyncHotelDetailCommand : IRequest<ResponseModel<string>>
    {
    }

    public class SyncHotelDetailCommandHandler : IRequestHandler<SyncHotelDetailCommand, ResponseModel<string>>
    {
        private readonly IMediator _mediator;
        public SyncHotelDetailCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseModel<string>> Handle(SyncHotelDetailCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new StartTravelAffiliateSyncCommand
            {
                Steps = new List<string> { TravelAffiliateSyncStep.Content, TravelAffiliateSyncStep.Price }
            }, cancellationToken);
            return new ResponseModel<string>
            {
                Data = result.Data.ToString(),
                Succeeded = result.Succeeded,
                Message = result.Message
            };
        }
    }
}
