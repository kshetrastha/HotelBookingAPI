using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("ChildConfig", Schema = "Hotel")]
    public class ChildConfig : EntityBase
    {
        [MaxLength(250)]
        public string Name { get; set; }
        public int FromAge { get; set; }
        public int ToAge { get; set; }

        [ForeignKey("HotelConfigurationId")]
        public HotelConfiguration HotelConfiguration { get; set; } = default!;
        public Guid HotelConfigurationId { get; set; }
    }
}
