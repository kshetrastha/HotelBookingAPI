using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Destination.DatabaseModel
{
    [Table("LocalWeather", Schema = "Tour")]
    public class LocalWeather : EntityBase
    {
        public int StartMonth { get; set; }
        public int StartTemp { get; set; }
        public int EndMonth { get; set; }
        public int EndTemp { get; set; }

        [ForeignKey("PopularDestiationId")]
        public PopularDestiation PopularDestiation { get; set; } = default!;
        public Guid PopularDestiationId { get; set; }
    }
}
