using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    public class UpdateViewJob : IJob
    {
        private readonly IScheduledTaskService _scheduledTask;

        public UpdateViewJob(IScheduledTaskService scheduledTask)
        {
            _scheduledTask = scheduledTask;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _scheduledTask.UpdateHotelView();
        }
    }
}
