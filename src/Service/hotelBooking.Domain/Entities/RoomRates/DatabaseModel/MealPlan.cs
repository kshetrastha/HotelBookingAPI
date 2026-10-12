using hotelBooking.Domain.Entities.Master.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("MealPlan", Schema = "HotelRate")]
    public class MealPlan : EntityBase
    {
        public bool IsIncluded { get; set; }
        public int? Pax { get; set; }
        public decimal? Charge { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }

        [ForeignKey("MealTypeId")]
        public MealType MealType { get; set; }
        public Guid MealTypeId { get; set; }

        [ForeignKey("RateId")]
        public Rate Rate { get; set; }
        public Guid RateId { get; set; }

        public virtual ICollection<ChildMealPlan>? ChildMealPlan { get; set; }
    }
}
