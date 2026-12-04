using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.TravelPrologue.Sync;
using MediatR;

namespace hotelBooking.Application.Features.Region.Command.EnableCountryForTp
{
    public class EnableCountryForTpCommand : IRequest<ResponseModel<string>>
    {
        public List<int> CountryIds { get; set; } = new();
        public bool IsEnable { get; set; }
        public bool IsAllCountry { get; set; }

    }
    public class EnableCountryForTpCommandHandler : IRequestHandler<EnableCountryForTpCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repo;
        private readonly IMediator _mediator;

        public EnableCountryForTpCommandHandler(IRepositoryManager repo, IMediator mediator)
        {
            _repo = repo;
            _mediator = mediator;
        }
        public async Task<ResponseModel<string>> Handle(EnableCountryForTpCommand request, CancellationToken cancellationToken)
        {
            var resp = await _repo.regionRepository.EnableDisableTravelPrologueCountry(request);
            if (resp.Succeeded && request.IsEnable)
            {
                // fetch hotels, content and prices of the newly enabled countries straight away
                var sync = await _mediator.Send(new StartTravelAffiliateSyncCommand
                {
                    CountryIds = request.IsAllCountry ? new List<int>() : request.CountryIds
                }, cancellationToken);
                resp.Message = $"{resp.Message}. {sync.Message}";
            }
            return resp;
        }
    }
}
