using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities
{
    public class GetHotelRoomAmenitiesQueryHandler : IRequestHandler<GetHotelRoomAmenitiesQuery, ResponseModel<HotelRoomAmenitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetHotelRoomAmenitiesQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<HotelRoomAmenitiesPaginationDto>> Handle(GetHotelRoomAmenitiesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomAmenitiesRepository.GetListAsync(request);
                return new ResponseModel<HotelRoomAmenitiesPaginationDto>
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
