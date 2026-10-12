using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelBeddingType", Schema = "Hotel")]
    public class HotelBeddingType : EntityBase
    {
        public bool IsProvided { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

        [ForeignKey("BeddingTypeId")]
        public BeddingType BeddingType { get; set; }
        public Guid BeddingTypeId { get; set; }

        public virtual ICollection<BeddingRoomTypeMatrix>? BeddingRoomTypeMatrix { get; set; }
    }
}
