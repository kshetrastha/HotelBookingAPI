using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail.Model;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail
{
    public class GetChargeableDetailQueryHandler : IRequestHandler<GetChargeableDetailQuery, ResponseModel<ChargeableDetailModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetChargeableDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<ChargeableDetailModel>> Handle(GetChargeableDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.chargeablesRepository.GetDetail(request);
            return new ResponseModel<ChargeableDetailModel>(true, MessageConstants.Fetched, data);
        }
    }
}
