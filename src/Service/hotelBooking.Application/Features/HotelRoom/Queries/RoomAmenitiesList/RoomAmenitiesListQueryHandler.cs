using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList
{
    public class RoomAmenitiesListQueryHandler : IRequestHandler<RoomAmenitiesListQuery, ResponseModel<List<HotelRoomAmenitiesDto>>>
    {
        private readonly IRepositoryManager _repository;

        public RoomAmenitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<HotelRoomAmenitiesDto>>> Handle(RoomAmenitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomAmenitiesRepository.GetList(request);
                data.Where(x => x.HotelRoomTypeId == new Guid()).ToList().ForEach(i => i.HotelRoomTypeId = request.RoomTypeId);
                return new ResponseModel<List<HotelRoomAmenitiesDto>>()
                {
                    Data = data,
                    Succeeded = true,
                    Message = "Fetched Successfully."
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
