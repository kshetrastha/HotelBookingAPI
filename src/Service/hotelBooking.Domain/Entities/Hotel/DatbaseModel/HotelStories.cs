using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("HotelStories", Schema = "Hotel")]
    public class HotelStories : EntityBase
    {
        public int FloorNo { get; set; }
        [MaxLength(250)]
        public string? Name { get; set; }

        [ForeignKey("HotelConfigurationId")]
        public HotelConfiguration HotelConfiguration { get; set; } = default!;
        public Guid HotelConfigurationId { get; set; }
    }
}
