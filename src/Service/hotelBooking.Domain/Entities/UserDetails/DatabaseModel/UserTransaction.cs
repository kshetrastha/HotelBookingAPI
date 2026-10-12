using hotelBooking.Domain.Entities.Booking.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.UserDetails.DatabaseModel
{
    [Table("Transaction", Schema = "Users")]
    public class UserTransaction : EntityBase
    {
        public string AspNetUserId { get; set; } = null!;
        public string BookingNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal PointUsed { get; set; }
        public decimal PointGained { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public TransactionForEnum TransactionFor { get; set; } = TransactionForEnum.HotelBooking;
        public decimal GlobalLoyaltyPoint { get; set; }
        public decimal LoyaltyAllocation { get; set; }
        
        public Guid BookingDetailId { get; set; }
    }
}
