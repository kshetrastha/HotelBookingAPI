using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RoomType", Schema = "Master")]
    public class RoomType : MasterEntityBase
    {
        public virtual ICollection<HotelRoomType>? HotelRoomTypes { get; set; }
    }
}
