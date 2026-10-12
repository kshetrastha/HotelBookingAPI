using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("InventoryConfiguration", Schema = "Hotel")]
    public class InventoryConfiguration : EntityBase
    {
        public int Adult { get; set; }
        public int Child { get; set; }
        public int AdultEB { get; set; } //EB --> Extra Bed
        public int ChildEB { get; set; }

        [ForeignKey("BeddingRoomTypeMatrixId")]
        public BeddingRoomTypeMatrix BeddingRoomTypeMatrix { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
    }
}
