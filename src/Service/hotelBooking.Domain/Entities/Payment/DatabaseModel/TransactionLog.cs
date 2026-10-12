using hotelBooking.Shared.Enumerations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Payment.DatabaseModel
{
    [Table("TransactionLog", Schema = "Payment")]
    public class TransactionLog : EntityBase
    {
        public TransactionType TransactionType { get; set; }
        public string TransTypeDesc { get; set; }

        public TransactionForEnum TransactionForType { get; set; }
        public string TransactionFor { get; set; }

        public decimal Amount { get; set; }
        public string? AspNetUserId { get; set; }
        public string BookingId { get; set; }
        public PaymentGateway PaymentGateway { get; set; }

        public string? TransactionId { get; set; }
        public string? TransactionFrom { get; set; }
        public string Request { get; set; }
        public string? Response { get; set; }
        public string? Remarks { get; set; }
    }
}
