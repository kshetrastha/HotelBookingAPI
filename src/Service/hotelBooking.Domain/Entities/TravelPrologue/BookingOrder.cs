using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;

namespace hotelBooking.Domain.Entities.TravelPrologue
{
    [Table("BookingOrder", Schema = "Prologue")]

    public class BookingOrder : EntityBase
    {
        public string UserId { get; set; } = null!;
        public string HotelId { get; set; } = null!;
        public string BookingSource { get; set; } = null!;
        public string SelectedRoomJson { get; set; } = null!;
        public string Currency { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime CheckinDate { get; set; }
        public DateTime CheckoutDate { get; set; }

        public int BookingStatus { get; set; }
        public DateTime? BookingDate { get; set; }

        public int PaymentStatus { get; set; }
        public string? PaymentRequest { get; set; }
        public string? PaymentResponse { get; set; }
        public DateTime? PaymentDate { get; set; }
        public DateTime? RefundDate { get; set; }
        public string? BookingRef { get; set; }
        public string ContactPersonJson { get; set; } = string.Empty;
        public string? TransactionId { get; set; } //SenangPay Transaction Id
        public string? TransactionFrom { get; set; } 
        public string RoomInfo { get; set; } = string.Empty;
        public decimal Surcharge { get; set; }
    }
}
