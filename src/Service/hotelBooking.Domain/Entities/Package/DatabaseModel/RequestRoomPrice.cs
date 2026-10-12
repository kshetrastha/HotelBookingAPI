using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Package.DatabaseModel;
[Table("RequestRoomPrice", Schema = "Package")]
public class RequestRoomPrice : EntityBase
{
    public string RoomType { get; set; }
    public string RoomWithPrice { get; set; }
    public decimal TotalPrice { get; set; }

    [ForeignKey("BookingDetailId")]
    public BookingDetail BookingDetail { get; set; } = default!;
    public Guid BookingDetailId { get; set; }
}
