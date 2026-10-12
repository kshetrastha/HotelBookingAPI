using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Booking
{
    public interface IBookedRoomsService : IRepositoryBase<BookedRooms>
    {
    }
}
