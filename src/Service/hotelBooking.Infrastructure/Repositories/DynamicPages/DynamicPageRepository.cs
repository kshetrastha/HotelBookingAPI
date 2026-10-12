using hotelBooking.Application.Contracts.Persistence.DynamicPages;
using hotelBooking.Domain.Entities.DynamicPages.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.DynamicPages
{
    public class DynamicPageRepository : RepositoryBase<DynamicPage>, IDynamicPageRepository
    {
        public DynamicPageRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }
    }
}
