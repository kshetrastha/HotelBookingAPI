using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.HotelRoom.DatabaseModel
{
    [Table("Inclusions", Schema = "Hotel")]
    public class Inclusions : EntityBase
    {
        [MaxLength(250)]
        public string Name { get; set; }
        public string? Description { get; set; }

        [ForeignKey("BeddingRoomTypeMatrixId")]
        public BeddingRoomTypeMatrix BeddingRoomTypeMatrix { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
    }
}
