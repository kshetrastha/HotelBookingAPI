using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRates
{
    public class GetAllRatesQueryHandler : IRequestHandler<GetAllRatesQuery, ResponseModel<List<RatesDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllRatesQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<RatesDetailModel>>> Handle(GetAllRatesQuery request, CancellationToken cancellationToken)
        {
            var RateList = await _repository.rateRepository.GetAllRates(request);
            return new ResponseModel<List<RatesDetailModel>>(true, MessageConstants.Fetched, RateList);
        }

    }
}
