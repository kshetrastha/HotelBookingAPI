using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig.Dto;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig
{
    public class GetAllPaymentConfigQuery : PaginationModel, IRequest<ResponseModel<PaymentConfigPaginationModel>>
    {
        public string? Keyword { get; set; }
        public int ActiveStatus { get; set; }
    }
}
