using FrontDesk.Interface.Common;
using FrontDesk.Models.Booking;

namespace FrontDesk.Interface.Booking;

public interface IBookingService : ITransientService
{
    Task<HotelTransactionPaginationModel> GetAll(HotelTransactionPaginationModel model);
    Task<ExendedBookingDetailModel> Detail(string Id);
}
