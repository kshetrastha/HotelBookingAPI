using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Infrastructure.Scheduler.Jobs;
using Quartz;

namespace hotelBooking.Infrastructure.Repositories.Scheduler
{
    public class JobScheduleService : IJobScheduleService
    {
        private readonly ISchedulerFactory _factory;

        public JobScheduleService(ISchedulerFactory factory)
        {
            _factory = factory;
        }

        public async Task RefreshViewTrigger()
        {
            IScheduler scheduler = await _factory.GetScheduler();
            await scheduler.TriggerJob(new JobKey(nameof(UpdateViewJob)));
        }

        public async Task TriggerTravelAffiliateSync(Guid runId)
        {
            IScheduler scheduler = await _factory.GetScheduler();
            await scheduler.TriggerJob(new JobKey(TravelAffiliateSyncJobKeys.FullSync),
                new JobDataMap { { TravelAffiliateSyncJob.RunIdKey, runId.ToString() } });
        }

        public async Task TriggerJob(string jobKey)
        {
            IScheduler scheduler = await _factory.GetScheduler();
            await scheduler.TriggerJob(new JobKey(jobKey));
        }

        public async Task UpdateJobSchedule(string jobKey, string cronExpression)
        {
            IScheduler scheduler = await _factory.GetScheduler();
            //var scheduler = await _factory.GetScheduler();

            var triggerKey = new TriggerKey($"{jobKey}-trigger");

            var newTrigger = TriggerBuilder.Create()
                .WithIdentity(triggerKey)
                .ForJob(jobKey)
                .WithCronSchedule(cronExpression)
                .Build();

            await scheduler.RescheduleJob(triggerKey, newTrigger);
        }
    }
}
