using FrontDesk.Interface.Common;
using FrontDesk.Models.Allotment;
using FrontDesk.Models.Booking;
using FrontDesk.Models.Common;
using FrontDesk.Models.HotelSearch;

namespace FrontDesk.Interface.RoomSearch;

public interface IRoomSearchService : ITransientService
{
    Task<List<HotelRoomTypeListModel>> GetList(Guid HotelId);
    Task<List<RoomWithAllotmentModel>> GetRooms(HotelSearchModel model);
    Task<List<RoomWithAllotmentModel>> GetRooms(DateOnly CheckInDate, DateOnly CheckOutDate, string hotelId);
    Task<ResponseModel<List<HotelRateModel>>> PriceList(Guid BeddingRoomTypeMatrixId, DateOnly CheckInDate, DateOnly CheckOutDate, Guid RatePlanId);
    Task<ResponseModel<string>> CreateBooking(HotelReservationModel model);
    Task<ReservationRoomListModel> ReservationRoom(string Id);
    Task<List<RoomNumberList>> ReservationRoom(List<Guid> Ids);
    Task<ResponseModel<string>> CreateReservation(ReservationRoomListModel model);
}
