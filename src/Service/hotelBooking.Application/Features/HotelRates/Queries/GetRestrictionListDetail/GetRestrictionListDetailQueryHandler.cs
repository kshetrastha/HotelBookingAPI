using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionListDetail
{
    public class GetRestrictionListDetailQueryHandler : IRequestHandler<GetRestrictionListDetailQuery, ResponseModel<List<HotelRestrictionDetailModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetRestrictionListDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelRestrictionDetailModel>>> Handle(GetRestrictionListDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelRestrictionRepository.GetListDetail(request);
            return new ResponseModel<List<HotelRestrictionDetailModel>>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
