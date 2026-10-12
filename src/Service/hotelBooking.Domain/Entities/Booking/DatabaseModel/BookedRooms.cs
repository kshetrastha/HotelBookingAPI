using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel
{
    [Table("SelectedRoom", Schema = "Booking")]
    public class BookedRooms : EntityBase
    {
        [ForeignKey("RatePlanId")]
        public RatePlan RatePlan { get; set; }
        public Guid RatePlanId { get; set; }

        [ForeignKey("BeddingRoomTypeMatrixId")]
        public BeddingRoomTypeMatrix BeddingRoomTypeMatrix { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }

        [ForeignKey("HotelId")]
        public HotelDetails HotelDetails { get; set; }
        public Guid HotelId { get; set; }

        [ForeignKey("HotelRoomTypeId")]
        public HotelRoomType HotelRoomType { get; set; }
        public Guid HotelRoomTypeId { get; set; }

        public int NoOfRoom { get; set; }
        public string RoomName { get; set; }
        public double PriceSelected { get; set; }

        public int Adult { get; set; }
        public int Child { get; set; }
        public int Infant { get; set; }
        public bool CWB { get; set; }
        public bool CNB { get; set; }

        [ForeignKey("BookingDetailId")]
        public BookingDetail BookingDetail { get; set; } = default!;
        public Guid BookingDetailId { get; set; }

        public virtual ICollection<BookingMeal>? MealList { get; set; }
        public virtual ICollection<BookedRoomDetail>? BookedRoomDetail { get; set; } = new List<BookedRoomDetail>();
    }
}
