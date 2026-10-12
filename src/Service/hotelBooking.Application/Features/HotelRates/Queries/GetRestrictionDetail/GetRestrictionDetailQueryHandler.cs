using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionDetail
{
    public class GetRestrictionDetailQueryHandler : IRequestHandler<GetRestrictionDetailQuery, ResponseModel<HotelRestrictionDetailModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetRestrictionDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelRestrictionDetailModel>> Handle(GetRestrictionDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelRestrictionRepository.GetDetail(request);
            return new ResponseModel<HotelRestrictionDetailModel>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
