using Dapper;
using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace hotelBooking.Infrastructure.Repositories.ScheduledTask
{
    public class ScheduledTaskService : DbConnector, IScheduledTaskService
    {
        public ScheduledTaskService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task UpdateHotelView()
        {
            using var connection = CreateConnection();
            {
                await Task.WhenAll(connection.QueryMultipleAsync("SP_Rate_Allotment_View", new { viewName = "HotelRatesDetail1", }, commandType: CommandType.StoredProcedure));
                await connection.QueryMultipleAsync("SP_Rate_Allotment_View", new { viewName = "HotelRatesDetail2", }, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
