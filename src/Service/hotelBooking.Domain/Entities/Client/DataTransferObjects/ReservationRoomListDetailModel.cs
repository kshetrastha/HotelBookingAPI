namespace hotelBooking.Domain.Entities.Client.DataTransferObjects;
public class ReservationRoomListDetailModel
{
    public Guid Id { get; set; }
    public Guid HotelRoomTypeId { get; set; }
    public string RoomName { get; set; }
    public int NoOfRoom { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }
    public List<BookedRoomDetailModel> BookedRoomDetail { get; set; } = new();
}
public class BookedRoomDetailModel
{
    public Guid BookedRoomsId { get; set; }
    public Guid HotelRoomNumberId { get; set; }
    public List<UserListModel> UserList { get; set; } = new();
}

public class UserListModel
{
    public string FullName { get; set; }
    public string Country { get; set; }
    public List<DocumentListModel>? DocumentList { get; set; }
}