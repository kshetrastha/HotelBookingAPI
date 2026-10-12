using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.RoomRates.DatabaseModel
{
    [Table("Restriction", Schema = "HotelRate")]
    public class HotelRestriction : EntityBase
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int DaysBeforeArrival { get; set; }
        public int DaysWithinArrival { get; set; }
        public int MinNight { get; set; }
        public int MinRoom { get; set; }
        public int MaxRoom { get; set; }
        public int MinAdult { get; set; }
        public int MinChild { get; set; }

        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }
    }
}
