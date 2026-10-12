using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities
{
    public class GetHotelRoomFacilitiesQueryHandler : IRequestHandler<GetHotelRoomFacilitiesQuery, ResponseModel<HotelRoomFacilitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelRoomFacilitiesQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelRoomFacilitiesPaginationDto>> Handle(GetHotelRoomFacilitiesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomFacilitiesRepository.GetListAsync(request);
                return new ResponseModel<HotelRoomFacilitiesPaginationDto>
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
