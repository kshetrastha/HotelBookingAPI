using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.Enumerations.BookingEnumerations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Hotel.Queries.GetBookingOrderStatus
{
    public class GetBookingOrderStatus : IRequest<ResponseModel<string>>
    {
        public string BookingOrderId { get; set; }

    }
    public class GetBookingOrderStatusHandler : IRequestHandler<GetBookingOrderStatus, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public GetBookingOrderStatusHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(GetBookingOrderStatus request, CancellationToken cancellationToken)
        {


            Guid.TryParse(request.BookingOrderId, out var id);
            var bookingOrder = _repository.bookingOrderRepository.FindById(id);
            if (bookingOrder == null)
            {
                var data = _repository.bookingDetailRepository.FindByCondition(x => x.BookingNumber == request.BookingOrderId, true)
                          .FirstOrDefault();
                if (data == null)
                    return new ResponseModel<string>()
                    {
                        Succeeded = false,
                        Message = "Booking order not found."
                    };
                if(data.PaymentStatus == Shared.Enumerations.BookingEnumerations.PaymentStatusEnum.Paid)
                {
                    return new ResponseModel<string>()
                    {
                        Data = $"{request.BookingOrderId}",
                        Succeeded = true,
                        Message = "Payment is successful."
                    };
                }
                return new ResponseModel<string>()
                {
                    Data = data.PaymentStatus.ToString(),
                    Succeeded = false,
                    Message = "Payment not done Yet"
                };

            }
            if (bookingOrder.PaymentStatus == (int)PaymentStatusEnum.Paid)
            {
                return new ResponseModel<string>()
                {
                    Data = $"TP-{bookingOrder.Id}",
                    Succeeded = true,
                    Message = "Payment is successful."
                };
            }
            else
            {
                return new ResponseModel<string>()
                {
                    Data = bookingOrder.PaymentStatus.ToString(),
                    Succeeded = false,
                    Message = "Payment not done Yet"
                };
            }

        }
    }
}
