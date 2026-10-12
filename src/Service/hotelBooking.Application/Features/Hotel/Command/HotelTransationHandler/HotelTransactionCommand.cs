using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.HotelTransationHandler
{
    public class HotelTransactionCommand : IRequest<ResponseModel<string>>
    {
        public string BookingNumber { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal HotelAmount { get; set; }
        public decimal ComissionPercentage { get; set; }
        public PaymentStatusEnum PaymentStatus { get; set; }

        public Guid BookingDetailId { get; set; }

        public Guid HotelDetailsId { get; set; }

        public bool IsWalkIn { get; set; }
        public decimal Commission { get; set; }
        public PaymentStatusEnum CommissionStatus { get; set; }
    }
}
