using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("HotelRoomFacilities", Schema = "Hotel")]
    public class HotelRoomFacilities : EntityBase
    {
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

        [ForeignKey("RoomFacilitiesId")]
        public RoomFacilities RoomFacilities { get; set; }
        public Guid RoomFacilitiesId { get; set; }
    }
}
