using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList
{
    public class GetHotelBeddingTypeListQueryHandler : IRequestHandler<GetHotelBeddingTypeListQuery, ResponseModel<HotelBeddingTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelBeddingTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelBeddingTypePaginationDto>> Handle(GetHotelBeddingTypeListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelBeddingTypeRepository.GetListAsync(request);
            return new ResponseModel<HotelBeddingTypePaginationDto> { Data = data, Message = "Fetched successfully.", Succeeded = true };
        }
    }
}
