using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("ChildMealPlan", Schema = "HotelRate")]
    public class ChildMealPlan : EntityBase
    {
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }

        [ForeignKey("MealPlanId")]
        public MealPlan MealPlan { get; set; }
        public Guid MealPlanId { get; set; }

        [ForeignKey("ChildConfigId")]
        public ChildConfig ChildConfig { get; set; }
        public Guid ChildConfigId { get; set; }
    }
}
