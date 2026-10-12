using hotelBooking.Domain.Common.Client;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BookingEnumerations;

namespace hotelBooking.Domain.Entities.Booking.DataTransferObjects
{
    public class BookingDetailDto : BasicHotelSearchModel
    {
        public Guid Id { get; set; }
        public string DateRange
        {
            get
            {
                return $"{CheckInDate} - {CheckOutDate}";
            }
        }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public string BookingNumber { get; set; }
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public List<SelectedHotelRoomDto> RoomList { get; set; }
        public decimal DisplayAmount { get; set; } // converted amount
        public string Currency { get; set; } = string.Empty;
    }
}
