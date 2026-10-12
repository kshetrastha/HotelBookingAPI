using hotelBooking.Application.Contracts.Persistence.Client;
using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Client
{
    public class SearchHistoryService : RepositoryBase<SearchHistory>, ISearchHistoryService
    {
        public SearchHistoryService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }
    }
}
