using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.UserDetails
{
    public interface IUserTransactionRepository : IRepositoryBase<UserTransaction>
    {
    }
}
