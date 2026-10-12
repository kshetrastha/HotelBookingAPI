using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("BeddingRoomTypeAttribute", Schema = "Hotel")]

    public class BeddingRoomTypeAttribute : EntityBase
    {
        public bool IsProvided { get; set; }
        public string? Description { get;set; }

        [ForeignKey("RoomAttributeId")]
        public RoomAttribute RoomAttribute { get; set; }
        public Guid RoomAttributeId { get; set; }

        [ForeignKey("BeddingRoomTypeMatrixId")]
        public BeddingRoomTypeMatrix BeddingRoomTypeMatrix { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
    }
}
