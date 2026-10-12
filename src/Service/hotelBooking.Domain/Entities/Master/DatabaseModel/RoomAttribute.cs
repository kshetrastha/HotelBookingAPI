using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RoomAttribute", Schema = "Master")]
    public class RoomAttribute : MasterEntityBase
    {
        public virtual ICollection<BeddingRoomTypeAttribute>? BeddingRoomTypeAttribute { get; set; }
    }
}
