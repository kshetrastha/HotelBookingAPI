using hotelBooking.Application.Contracts.Persistence.Booking;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Booking
{
    public class BookedRoomsService : RepositoryBase<BookedRooms>, IBookedRoomsService
    {
        public BookedRoomsService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {

        }
    }
}
