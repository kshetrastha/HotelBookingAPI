using hotelBooking.Domain.Entities.Client.DatabaseModel;
using hotelBooking.Domain.Entities.Package.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Booking.DatabaseModel
{
    [Table("Detail", Schema = "Booking")]
    public class BookingDetail : EntityBase
    {
        //Status
        public BookingStatusEnum BookingStatus { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }

        //Booking Details
        public DateOnly CheckInDate { get; set; }
        public DateOnly? CheckOutDate { get; set; }
        public int Room { get; set; }
        public int Adult { get; set; }
        public int Child { get; set; }

        //Transaction details
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DiscountAmount { get; set; }

        //Services
        public string BookingNumber { get; set; }
        public TransactionForEnum Service { get; set; }
        public Guid? ServiceId { get; set; }
        public bool IsPaidToHotel { get; set; }


        // Payment Details
        public string? PaymentRequest { get; set; }
        public string? TransactionId { get; set; } //SenangPay Transaction Id
        public string? PaymentResponse { get; set; }
        public string? TransactionFrom { get; set; }

        // Last transaction Message
        public string? Message { get; set; }

        public ContactPerson ContactPerson { get; set; } 
        public List<BookingDetailList> BookingDetailList { get; set; }
        //Hotel Booking
        public virtual ICollection<BookedRooms>? RoomList { get; set; }
        //Package Booking
        public virtual ICollection<RequestRoomPrice>? PackageList { get; set; }
        public TransferRequest TransferRequest { get; set; }
    }
}
