using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("Chargeables", Schema = "HotelRate")]
    public class Chargeables : EntityBase
    {
        [MaxLength(250)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Markup { get; set; }
        public bool IsChargedUpfront { get; set; }
        public bool IsPerNightPerPax { get; set; }
        public bool IsChild {  get; set; }  
        public DateOnly EndDate { get; set; }
        public DateOnly StartDate { get; set; }

        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }
    }
}
