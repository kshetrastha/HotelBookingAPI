using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Hotel.DatbaseModel
{
    [Table("Transaction", Schema = "Hotel")]
    public class HotelTranscation : EntityBase
    {
        public string BookingNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal HotelAmount { get; set; }
        public decimal ComissionPercentage { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public string? Response { get; set; }
        public string? Request { get; set; }
        public string? Message { get; set; }

        public bool IsWalkIn { get; set; }
        public decimal Commission { get; set; }
        public PaymentStatusEnum CommissionStatus { get; set; }

        [ForeignKey("BookingDetailId")]
        public BookingDetail BookingDetail { get; set; } = default!;
        public Guid BookingDetailId { get; set; }

        [ForeignKey("HotelDetailsId")]
        public HotelDetails HotelDetails { get; set; } = default!;
        public Guid HotelDetailsId { get; set; }
    }
}
