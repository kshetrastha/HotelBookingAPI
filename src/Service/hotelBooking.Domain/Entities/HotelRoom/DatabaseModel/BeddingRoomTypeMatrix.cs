using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("BeddingRoomTypeMatrix", Schema = "Hotel")]
    public class BeddingRoomTypeMatrix : EntityBase
    {
        public bool IsEnabled { get; set; }
        public bool IsExtraBed { get; set; }
        [MaxLength(250)]
        public string Name { get; set; } = default!;
        public int MaxAdultOccupancy { get; set; }
        public int MaxChildOccupancy { get; set; }
        public bool IsShared { get; set; }
        [MaxLength(10)]
        public string? AvailableRooms { get; set; } = default!;

        [MaxLength(10)]
        public string? RoomNumber { get; set; } = default!;
        public string? Description { get; set; }

        public int? MaxExtraBed{ get; set; }

        public int? AdultCountEB{ get; set; }  //EB --> Extra Bed
        public int? ChildCountEB{ get; set; }


        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }

        [ForeignKey("HotelBeddingTypeId")]
        public HotelBeddingType HotelBeddingType { get; set; }
        public Guid HotelBeddingTypeId { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

        public virtual ICollection<BeddingRoomTypeAttribute>? BeddingRoomTypeAttribute { get; set; }
        public virtual ICollection<InventoryConfiguration>? InventoryConfiguration { get; set; }
        public virtual ICollection<Inclusions>? Inclusions { get; set; }
        public virtual ICollection<Rate>? Rate { get; set; }
    }
}
