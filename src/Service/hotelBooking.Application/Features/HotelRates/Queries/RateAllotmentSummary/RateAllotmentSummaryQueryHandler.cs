using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary
{
    public class RateAllotmentSummaryQueryHandler : IRequestHandler<RateAllotmentSummaryQuery, ResponseModel<List<RateAllotmentSummaryModel>>>
    {
        private readonly IRepositoryManager _repository;

        public RateAllotmentSummaryQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<RateAllotmentSummaryModel>>> Handle(RateAllotmentSummaryQuery request, CancellationToken cancellationToken)
        {
            var RateList = await _repository.rateRepository.GetRateAllotmentSummary(request);
            return new ResponseModel<List<RateAllotmentSummaryModel>>(true, MessageConstants.Fetched, RateList);
        }
    }
}
