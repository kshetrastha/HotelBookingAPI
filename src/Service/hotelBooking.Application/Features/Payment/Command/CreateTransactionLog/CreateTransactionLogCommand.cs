using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations;
using MediatR;

namespace hotelBooking.Application.Features.Payment.Command.CreateTransactionLog
{
    public class CreateTransactionLogCommand : IRequest<ResponseModel<string>>
    {
        public TransactionType TransactionType { get; set; }
        public TransactionForEnum TransactionForType { get; set; }
        public decimal Amount { get; set; }
        public string? AspNetUserId { get; set; }
        public string BookingId { get; set; }
        public PaymentGateway PaymentGateway { get; set; }
        public string? TransactionId { get; set; }
        public string Request { get; set; }
        public string? Remarks { get; set; }
    }
}
