using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("HotelRoomType", Schema = "Hotel")]
    public class HotelRoomType : EntityBase
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public string? Description { get; set; }

        [ForeignKey("RoomTypeId")]
        public RoomType? RoomType { get; set; }
        public Guid? RoomTypeId { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }

        public virtual ICollection<HotelRoomAmenities>? HotelRoomAmenities { get; set; }
        public virtual ICollection<HotelRoomFacilities>? HotelRoomFacilities { get; set; }
        public virtual ICollection<BeddingRoomTypeMatrix>? BeddingRoomTypeMatrix { get; set; }
        public virtual ICollection<HotelBeddingType>? HotelBeddingType { get; set; }
        public virtual ICollection<HotelCancellation>? HotelCancellation { get; set; }
    }
}
