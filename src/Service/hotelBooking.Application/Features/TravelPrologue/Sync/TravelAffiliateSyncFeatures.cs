using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Domain.Entities.TravelPrologue;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Sync
{
    #region Start a sync run

    /// <summary>
    /// Starts a Travel Affiliate sync.
    /// No CountryIds = all countries enabled for Travel Affiliate. TPCityId = one city only.
    /// Steps: any of Cities, HotelList, Content, Price (empty = all).
    /// </summary>
    public class StartTravelAffiliateSyncCommand : IRequest<ResponseModel<Guid>>
    {
        public List<int> CountryIds { get; set; } = new();
        public int? TPCityId { get; set; }
        public List<string> Steps { get; set; } = new();
    }

    public class StartTravelAffiliateSyncCommandHandler : IRequestHandler<StartTravelAffiliateSyncCommand, ResponseModel<Guid>>
    {
        private readonly ITravelAffiliateSyncService _sync;
        private readonly IJobScheduleService _scheduler;
        private readonly ICurrentUser _currentUser;

        public StartTravelAffiliateSyncCommandHandler(ITravelAffiliateSyncService sync, IJobScheduleService scheduler, ICurrentUser currentUser)
        {
            _sync = sync;
            _scheduler = scheduler;
            _currentUser = currentUser;
        }

        public async Task<ResponseModel<Guid>> Handle(StartTravelAffiliateSyncCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.GetUserId();
            var run = await _sync.QueueRunAsync(new TravelAffiliateSyncRequest
            {
                JobName = TravelAffiliateSyncJobKeys.FullSync,
                TriggerSource = "Manual",
                TriggeredBy = userId == Guid.Empty ? null : userId,
                TriggeredByName = _currentUser.GetUserEmail(),
                CountryIds = request.CountryIds ?? new List<int>(),
                TPCityId = request.TPCityId,
                Steps = TravelAffiliateSyncStep.Normalize(request.Steps)
            }, cancellationToken);

            await _scheduler.TriggerTravelAffiliateSync(run.Id);

            return new ResponseModel<Guid>
            {
                Succeeded = true,
                Data = run.Id,
                Message = $"Sync queued ({run.Scope}: {run.Steps}). It runs after any sync already in progress."
            };
        }
    }

    #endregion

    #region Run history

    public class GetTravelAffiliateSyncRunsQuery : IRequest<ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRun>>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Status { get; set; }
        public string? TriggerSource { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public class GetTravelAffiliateSyncRunsQueryHandler : IRequestHandler<GetTravelAffiliateSyncRunsQuery, ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRun>>>
    {
        private readonly ITravelAffiliateSyncRunRepository _runs;
        public GetTravelAffiliateSyncRunsQueryHandler(ITravelAffiliateSyncRunRepository runs) => _runs = runs;

        public async Task<ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRun>>> Handle(GetTravelAffiliateSyncRunsQuery request, CancellationToken cancellationToken) =>
            new(await _runs.GetRuns(request.PageNumber, request.PageSize, request.Status, request.TriggerSource, request.From, request.To));
    }

    public class TravelAffiliateSyncRunDetail
    {
        public TravelAffiliateSyncRun Run { get; set; } = null!;
        public List<TravelAffiliateSyncItemSummary> Summary { get; set; } = new();
    }

    public class GetTravelAffiliateSyncRunQuery : IRequest<ResponseModel<TravelAffiliateSyncRunDetail>>
    {
        public Guid Id { get; set; }
    }

    public class GetTravelAffiliateSyncRunQueryHandler : IRequestHandler<GetTravelAffiliateSyncRunQuery, ResponseModel<TravelAffiliateSyncRunDetail>>
    {
        private readonly ITravelAffiliateSyncRunRepository _runs;
        public GetTravelAffiliateSyncRunQueryHandler(ITravelAffiliateSyncRunRepository runs) => _runs = runs;

        public async Task<ResponseModel<TravelAffiliateSyncRunDetail>> Handle(GetTravelAffiliateSyncRunQuery request, CancellationToken cancellationToken)
        {
            var run = await _runs.GetRun(request.Id);
            if (run == null)
            {
                return new ResponseModel<TravelAffiliateSyncRunDetail> { Succeeded = false, Message = "Sync run not found" };
            }
            return new(new TravelAffiliateSyncRunDetail { Run = run, Summary = await _runs.GetItemSummary(run.Id) });
        }
    }

    public class GetTravelAffiliateSyncRunItemsQuery : IRequest<ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>>>
    {
        public Guid RunId { get; set; }
        public string? Step { get; set; }
        public string? Action { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class GetTravelAffiliateSyncRunItemsQueryHandler : IRequestHandler<GetTravelAffiliateSyncRunItemsQuery, ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>>>
    {
        private readonly ITravelAffiliateSyncRunRepository _runs;
        public GetTravelAffiliateSyncRunItemsQueryHandler(ITravelAffiliateSyncRunRepository runs) => _runs = runs;

        public async Task<ResponseModel<TravelAffiliateSyncPage<TravelAffiliateSyncRunItem>>> Handle(GetTravelAffiliateSyncRunItemsQuery request, CancellationToken cancellationToken) =>
            new(await _runs.GetItems(request.RunId, request.Step, request.Action, request.Search, request.PageNumber, request.PageSize));
    }

    #endregion
}
