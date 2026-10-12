using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllPaymentConfig
{
    public class GetAllPaymentConfigQueryHandler : IRequestHandler<GetAllPaymentConfigQuery, ResponseModel<PaymentConfigPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllPaymentConfigQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<PaymentConfigPaginationModel>> Handle(GetAllPaymentConfigQuery request, CancellationToken cancellationToken)
        {
            var model = await _repository.hotelPaymentConfigRepository.GetAll(request);
            return new ResponseModel<PaymentConfigPaginationModel>()
            {
                Data = model,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
