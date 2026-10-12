using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType
{
    public class GetHotelRoomTypeQueryHandler : IRequestHandler<GetHotelRoomTypeQuery, ResponseModel<HotelRoomTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelRoomTypeQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelRoomTypePaginationDto>> Handle(GetHotelRoomTypeQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomTypeRepository.GetListAsync(request);
                return new ResponseModel<HotelRoomTypePaginationDto>
                {
                    Succeeded = true,
                    Message = "Fetched successfully.",
                    Data = data
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
