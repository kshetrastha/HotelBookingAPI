using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("HotelRoomAmenities", Schema = "Hotel")]
    public class HotelRoomAmenities : EntityBase
    {
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

        [ForeignKey("RoomAmenitiesId")]
        public RoomAmenities RoomAmenities { get; set; }
        public Guid RoomAmenitiesId { get; set; }
    }
}
