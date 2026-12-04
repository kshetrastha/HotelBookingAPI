using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using Microsoft.Extensions.Logging;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler.Jobs
{
    /// <summary>
    /// Runs a Travel Affiliate sync.
    /// - Manual runs: the API creates a TravelAffiliateSyncRun (Queued) and triggers this job with "runId" in the trigger data.
    /// - Cron runs: no runId; a run is created here for all enabled countries with the job's "steps".
    /// </summary>
    [DisallowConcurrentExecution]
    public class TravelAffiliateSyncJob : IJob
    {
        public const string RunIdKey = "runId";
        public const string StepsKey = "steps";

        private readonly ITravelAffiliateSyncService _syncService;
        private readonly ILogger<TravelAffiliateSyncJob> _logger;

        public TravelAffiliateSyncJob(ITravelAffiliateSyncService syncService, ILogger<TravelAffiliateSyncJob> logger)
        {
            _syncService = syncService;
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            var data = context.MergedJobDataMap;
            var runIdText = data.ContainsKey(RunIdKey) ? data.GetString(RunIdKey) : null;

            Guid runId;
            if (string.IsNullOrEmpty(runIdText) || !Guid.TryParse(runIdText, out runId))
            {
                var steps = data.ContainsKey(StepsKey) ? data.GetString(StepsKey) : null;
                var run = await _syncService.QueueRunAsync(new TravelAffiliateSyncRequest
                {
                    JobName = context.JobDetail.Key.Name,
                    TriggerSource = "Cron",
                    Steps = TravelAffiliateSyncStep.Normalize(steps?.Split(','))
                }, context.CancellationToken);
                runId = run.Id;
            }

            _logger.LogInformation("Travel Affiliate sync run {RunId} starting ({Job})", runId, context.JobDetail.Key.Name);
            await _syncService.ExecuteRunAsync(runId, context.FireInstanceId, context.CancellationToken);
            _logger.LogInformation("Travel Affiliate sync run {RunId} finished", runId);
        }
    }
}
