using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RoomAmenities", Schema = "Master")]
    public class RoomAmenities : MasterEntityBase
    {
        public virtual ICollection<HotelRoomAmenities>? HotelRoomAmenities { get; set; }
    }
}
