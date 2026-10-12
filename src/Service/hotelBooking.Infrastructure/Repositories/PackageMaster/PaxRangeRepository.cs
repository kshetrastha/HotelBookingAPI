using hotelBooking.Application.Contracts.Persistence.PackageMaster;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.PackageMaster;
public class PaxRangeRepository : RepositoryBase<PaxRange>, IPaxRangeRepository
{
    public PaxRangeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }
}
