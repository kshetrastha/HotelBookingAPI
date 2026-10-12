using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.GuideAndTips.DatabaseModel
{
    [Table("Guide", Schema = "Tour")]
    public class TourGuide : EntityBase
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
    }
}
