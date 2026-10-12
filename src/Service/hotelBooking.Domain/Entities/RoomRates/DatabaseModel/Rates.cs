using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("Rate", Schema = "HotelRate")]
    public class Rate : EntityBase
    {
        public DateOnly Date { get; set; }
        public int Day { get; set; }
        public required decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }

        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }

        [ForeignKey("BeddingRoomTypeMatrixId")]
        public BeddingRoomTypeMatrix BeddingRoomTypeMatrix { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }

        public virtual ICollection<MealPlan>? MealPlan { get; set; }

    }
}
