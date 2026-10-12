using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Booking;
public interface IBookedRoomDetailService : IRepositoryBase<BookedRoomDetail>
{
    Task<ExendedBookingDetailDto> getDetail(ExendedBookingDetailDto model,string Origin);
}
