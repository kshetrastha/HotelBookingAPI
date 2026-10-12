using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetChargeableList
{
    public class GetChargeableListQueryHandler : IRequestHandler<GetChargeableListQuery, ResponseModel<List<ChargeablesDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetChargeableListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<ChargeablesDto>>> Handle(GetChargeableListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.chargeablesRepository.GetList(request);
            return new ResponseModel<List<ChargeablesDto>>(true,MessageConstants.Fetched, data);
        }
    }
}
