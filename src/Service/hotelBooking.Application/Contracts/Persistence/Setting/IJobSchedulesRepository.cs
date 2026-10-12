using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Setting
{
    public interface IJobSchedulesRepository : IRepositoryBase<JobSchedules>
    {
        Task<JobSchedules?> GetByJobKey(string jobKey);
    }
}
