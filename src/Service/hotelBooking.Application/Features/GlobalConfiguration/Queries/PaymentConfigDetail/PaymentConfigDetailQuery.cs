using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.PaymentConfigDetail
{
    public class PaymentConfigDetailQuery : IRequest<ResponseModel<HotelPaymentConfig>>
    {
        public Guid Id { get; set; }
    }
}
