using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    public class InternalHotelRepository : RepositoryBase<InternalHotels>, IInternalHotelRepository
    {
        private readonly RepositoryContext _db;
        public InternalHotelRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _db = repositoryContext;
        }
    }
}
