using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;

[Table("HotelRoomNumber", Schema = "Hotel")]
public class HotelRoomNumber : EntityBase
{
    public string RoomNumber { get; set; } = default!;

    [ForeignKey("HotelRoomTypeId")]
    public HotelRoomType HotelRoomType { get; set; }
    public Guid HotelRoomTypeId { get; set; }
}
