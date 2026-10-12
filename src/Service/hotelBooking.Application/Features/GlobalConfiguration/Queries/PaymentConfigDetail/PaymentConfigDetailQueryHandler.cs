using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.PaymentConfigDetail
{
    public class PaymentConfigDetailQueryHandler : IRequestHandler<PaymentConfigDetailQuery, ResponseModel<HotelPaymentConfig>>
    {
        private readonly IRepositoryManager _repository;

        public PaymentConfigDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelPaymentConfig>> Handle(PaymentConfigDetailQuery request, CancellationToken cancellationToken)
        {
            var data = _repository.hotelPaymentConfigRepository.FindById(request.Id);
            return new ResponseModel<HotelPaymentConfig>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
