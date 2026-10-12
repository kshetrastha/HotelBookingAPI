using Application.Enum;

namespace Application.Models.Common
{
    public class StatusTransactionModel
    {
        public string BookingNumber { get; set; }
        public PaymentStatusEnum Status { get; set; }
        public bool IsUserStatus { get; set; }
    }
}
