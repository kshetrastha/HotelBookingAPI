using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelPaymentConfig
{
    public class GetHotelPaymentConfigQueryHandler : IRequestHandler<GetHotelPaymentConfigQuery, ResponseModel<HotelPaymentConfigDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelPaymentConfigQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<HotelPaymentConfigDto>> Handle(GetHotelPaymentConfigQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelConfigurationRepository.GetPaymentDetails(request);
            return new ResponseModel<HotelPaymentConfigDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
