using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Client
{
    public interface ISearchHistoryService : IRepositoryBase<SearchHistory>
    {
    }
}
