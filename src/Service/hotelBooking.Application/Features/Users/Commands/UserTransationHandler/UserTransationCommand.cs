using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.UserTransationHandler
{
    public class UserTransationCommand : IRequest<ResponseModel<string>>
    {
        public Guid BookingDetailId { get; set; }
        public string AspNetUserId { get; set; } = null!;
        public string BookingNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DiscountedAmount { get; set; }
        public decimal PointUsed { get; set; }
        public int PointGained { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }
        public TransactionForEnum TransactionFor { get; set; }
        public bool IsWalkIn { get; set; }
    }
}
