using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetHotelRestriction
{
    public class GetHotelRestrictionQueryHandler : IRequestHandler<GetHotelRestrictionQuery, ResponseModel<List<HotelRestrictionDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetHotelRestrictionQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelRestrictionDetailModel>>> Handle(GetHotelRestrictionQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelRestrictionRepository.GetList(request);
            return new ResponseModel<List<HotelRestrictionDetailModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
