
namespace hotelBooking.Application.Features.Scheduler
{
    public interface IJobScheduleService
    {
        Task RefreshViewTrigger();
        Task TriggerHotelDetailSync();
        Task UpdateJobSchedule(string jobKey, string cronExpression);
        Task TriggerJob(string jobKey);
    }
}
