using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail
{
    public class GetRatePlanDetailQueryHandler : IRequestHandler<GetRatePlanDetailQuery, ResponseModel<RatePlanDetailModel>>
    {
        private readonly IRepositoryManager _repository;
        public GetRatePlanDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RatePlanDetailModel>> Handle(GetRatePlanDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.ratePlanRepository.GetDetail(request);
            return new ResponseModel<RatePlanDetailModel>(true,MessageConstants.Fetched, data);
        }
    }
}
