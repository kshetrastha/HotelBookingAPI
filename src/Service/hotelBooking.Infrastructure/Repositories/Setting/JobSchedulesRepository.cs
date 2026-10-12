using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Setting
{
    public class JobSchedulesRepository : RepositoryBase<JobSchedules>, IJobSchedulesRepository
    {
        public JobSchedulesRepository(IConfiguration configuration, RepositoryContext repositoryContext)
            : base(configuration, repositoryContext)
        {
        }

        public async Task<JobSchedules?> GetByJobKey(string jobKey)
        {
            return await FindByCondition(x => x.JobKey == jobKey, false).FirstOrDefaultAsync();
        }
    }
}
