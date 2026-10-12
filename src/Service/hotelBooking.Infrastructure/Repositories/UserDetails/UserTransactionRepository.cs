using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.UserDetails
{
    public class UserTransactionRepository : RepositoryBase<UserTransaction>, IUserTransactionRepository
    {
        public UserTransactionRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }
    }
}
