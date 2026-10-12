using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Destination.DatabaseModel
{
    [Table("BestVisitTime", Schema = "Tour")]
    public class BestVisitTime : EntityBase
    {
        public int Month { get; set; }
        public string? Description { get; set; }

        [ForeignKey("PopularDestiationId")]
        public PopularDestiation PopularDestiation { get; set; } = default!;
        public Guid PopularDestiationId { get; set; }
    }
}
