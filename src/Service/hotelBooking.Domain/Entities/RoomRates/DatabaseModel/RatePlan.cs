using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("RatePlan", Schema = "HotelRate")]
    public class RatePlan : EntityBase
    {
        [MaxLength(150)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelDetailsId { get; set; }

        public virtual ICollection<Rate>? Rate { get; set; }
        public virtual ICollection<Chargeables>? Chargeables { get; set; }
        public virtual ICollection<Allotment>? Allotments { get; set; }
    }
}
