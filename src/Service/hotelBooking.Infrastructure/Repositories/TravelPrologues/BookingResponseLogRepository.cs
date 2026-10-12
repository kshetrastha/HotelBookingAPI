using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Domain.Entities.TravelPrologue;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.TravelPrologues
{
    public class BookingResponseLogRepository : RepositoryBase<BookingResponseLog>, IBookingResponseLogRepository
    {
        private readonly RepositoryContext _repositoryContext;
        public BookingResponseLogRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }
        public async Task SaveLog(BookingResponseLog log )
        {
            _repositoryContext.BookingResponseLog.Add(log);
            _repositoryContext.SaveChanges();
        }
    }
}
