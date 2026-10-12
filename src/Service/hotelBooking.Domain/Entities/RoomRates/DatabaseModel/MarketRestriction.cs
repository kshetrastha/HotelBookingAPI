using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("MarketRestriction", Schema = "HotelRate")]
    public class MarketRestriction : EntityBase
    {
        public bool IsSelected { get; set; }
        public decimal Surcharge { get; set; }
        public bool IsSurchargePercentage { get; set; }

        [ForeignKey("GroupNameId")]
        public GroupName GroupName { get; set; }
        public Guid GroupNameId { get; set; }

        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }
    }
}
