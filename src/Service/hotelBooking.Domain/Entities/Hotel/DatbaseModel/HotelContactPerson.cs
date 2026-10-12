using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelContactPerson", Schema = "Hotel")]
    public class HotelContactPerson : EntityBase
    {
        [MaxLength(250)]
        public required string Name { get; set; }
        public Guid ContactType { get; set; }
        [MaxLength(50)]
        public required string Phone { get; set; }
        [MaxLength(250)]
        public required string Email { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
