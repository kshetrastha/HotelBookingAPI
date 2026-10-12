using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan
{
    public class GetAllRatePlanQueryHandler : IRequestHandler<GetAllRatePlanQuery, ResponseModel<List<RatePlanListModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllRatePlanQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<RatePlanListModel>>> Handle(GetAllRatePlanQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.ratePlanRepository.GetAll(request);
            return new ResponseModel<List<RatePlanListModel>>(true, MessageConstants.Fetched, data);
        }
    }
}
