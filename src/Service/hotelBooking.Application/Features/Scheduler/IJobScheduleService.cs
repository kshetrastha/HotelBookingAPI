
namespace hotelBooking.Application.Features.Scheduler
{
    public interface IJobScheduleService
    {
        Task RefreshViewTrigger();
        /// <summary>Executes a queued Travel Affiliate sync run (see ITravelAffiliateSyncService.QueueRunAsync).</summary>
        Task TriggerTravelAffiliateSync(Guid runId);
        Task UpdateJobSchedule(string jobKey, string cronExpression);
        Task TriggerJob(string jobKey);
    }
}
