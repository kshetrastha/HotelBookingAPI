using FrontDesk.Models.HotelSearch;

namespace FrontDesk.Models.Booking;

public class ExendedBookingDetailModel : HotelReservationModel
{
    public new List<HotelRoomWithDetailDto> RoomList { get; set; }
}
public class HotelRoomWithDetailDto : BookHotelRoomModel
{
    public List<BookedRoomExtendedDetail> BookedRoomDetail { get; set; } = new();
}
public class BookedRoomExtendedDetail
{
    public Guid BookedRoomsId { get; set; }
    public Guid HotelRoomNumberId { get; set; }
    public string RoomNumber { get; set; }
    public List<ExtendedUserListModel> UserList { get; set; } = new();
}
public class ExtendedUserListModel
{
    public string FullName { get; set; }
    public string Country { get; set; }
    public List<ExtendedDocumentListModel>? DocumentList { get; set; } = new();
}
public class ExtendedDocumentListModel : DocumentListModel
{
    public string FrontPath { get; set; } = default!;
    public string? BackPath { get; set; }
}