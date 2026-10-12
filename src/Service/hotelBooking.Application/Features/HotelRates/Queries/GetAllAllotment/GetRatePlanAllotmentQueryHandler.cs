using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment.Model;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment
{
    public class GetRatePlanAllotmentQueryHandler : IRequestHandler<GetRatePlanAllotmentQuery, ResponseModel<List<AllotmentDetailModel>>>
    {

        private readonly IRepositoryManager _repository;
        public GetRatePlanAllotmentQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<AllotmentDetailModel>>> Handle(GetRatePlanAllotmentQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.allotmentRepository.GetDetail(request);
            return new ResponseModel<List<AllotmentDetailModel>>(true, MessageConstants.Fetched, data);
        }
    }
}
