using hotelBooking.Domain.Entities.Region.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Destination.DatabaseModel
{
    [Table("PopularDestiation", Schema = "Tour")]
    public class PopularDestiation : EntityBase
    {
        public string Description { get; set; }
        public string Visiting { get; set; }
        public string CulturalExp { get; set; }
        public string Tips { get; set; }
        public string GettingThere { get; set; }
        public string TimeZone { get; set; }
        public string Currency { get; set; }
        public string? Conversion { get; set; }

        [ForeignKey("StateId")]
        public State? State { get; set; }
        public int StateId { get; set; }

        [ForeignKey("CountryId")]
        public Country Country { get; set; }
        public int CountryId { get; set; }

        public List<LocalWeather> LocalWeather { get; set; }
        public List<BestVisitTime> BestVisitTime { get; set; }
    }
}
