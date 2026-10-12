using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetMarketRestriction
{
    public class GetMarketRestrictionQueryHandler : IRequestHandler<GetMarketRestrictionQuery, ResponseModel<List<MarketRestrictionDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetMarketRestrictionQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<MarketRestrictionDto>>> Handle(GetMarketRestrictionQuery request, CancellationToken cancellationToken)
        {
            await _repository.marketRestrictionRepository.AddNewData(request.RatePlanId);
            var data = await _repository.marketRestrictionRepository.GetList(request);
            return new ResponseModel<List<MarketRestrictionDto>> { Data = data, Succeeded = true, Message = MessageConstants.Fetched };
        }
    }
}
