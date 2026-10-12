using Microsoft.EntityFrameworkCore;
using hotelBooking.Infrastructure.Persistence.Context;

namespace hotelBooking.Infrastructure.Persistence.Initialization
{
    internal class ApplicationDbInitializer
    {
        private readonly RepositoryContext _dbContext;
        private readonly ApplicationDbSeeder _dbSeeder;

        public ApplicationDbInitializer(RepositoryContext dbContext, ApplicationDbSeeder dbSeeder)
        {
            _dbContext = dbContext;
            _dbSeeder = dbSeeder;
        }
        public async Task InitializeAsync(CancellationToken cancellationToken)
        {
            if (_dbContext.Database.GetMigrations().Any())
            {
                if ((await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
                {
                    await _dbContext.Database.MigrateAsync(cancellationToken);
                }
            }
            if (await _dbContext.Database.CanConnectAsync(cancellationToken))
            {
                await _dbSeeder.SeedDatabaseAsync(_dbContext, cancellationToken);
            }
        }
    }
}
