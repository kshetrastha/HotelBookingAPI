using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Master.DatabaseModel
{
    [Table("RoomFacilities", Schema = "Master")]
    public class RoomFacilities : MasterEntityBase
    {
        public virtual ICollection<HotelRoomFacilities>? HotelAmenities { get; set; }

    }
}
