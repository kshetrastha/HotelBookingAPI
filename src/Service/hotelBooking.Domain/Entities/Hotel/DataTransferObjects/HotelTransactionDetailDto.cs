using hotelBooking.Shared.Enumerations.BookingEnumerations;

namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelTransactionDetailDto
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid BookingDetailId { get; set; }
        public DateOnly CheckInDate { get; set; }
        public DateOnly CheckOutDate { get; set; }
        public string HotelName { get; set; }
        public string BookingNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal HotelAmount { get; set; }
        public decimal ComissionPercentage { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public PaymentStatusEnum HotelPaymentStatus { get; set; }
        public bool IsWalkIn { get; set; }
        public decimal Commission { get; set; }
        public PaymentStatusEnum CommissionStatus { get; set; }
        public Guid? TenantId { get; set; } 
        public string? TenantName { get; set; } = string.Empty;
    }
}
