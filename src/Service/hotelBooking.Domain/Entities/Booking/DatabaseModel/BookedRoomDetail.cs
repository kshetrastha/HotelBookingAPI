using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel;

[Table("SelectedRoomDetail", Schema = "Booking")]
public class BookedRoomDetail : EntityBase
{
    [ForeignKey("BookedRoomsId")]
    public BookedRooms BookedRooms { get; set; } = default!;
    public Guid BookedRoomsId { get; set; }

    [ForeignKey("HotelRoomNumberId")]
    public HotelRoomNumber? HotelRoomNumber { get; set; }
    public Guid? HotelRoomNumberId { get; set; }

    public int RoomNumber { get; set; }
    public int Adult { get; set; }
    public int Child { get; set; }

    public virtual ICollection<BookingUserDetail>? UserList { get; set; }

    public static BookedRoomDetail Create(Guid BookedRoomsId, Guid HotelRoomNumberId)
    {
        return new BookedRoomDetail
        {
            BookedRoomsId = BookedRoomsId,
            HotelRoomNumberId = HotelRoomNumberId,
            UserList = new List<BookingUserDetail>()
        };
    }
}
