using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.PaymentModel.SenangPayModels;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.PaymentUrl
{
    public class PaymentUrlQuery : IRequest<ResponseModel<CreateSenangPayModel>>
    {
        public string BookingNumber { get; set; }
    }
}