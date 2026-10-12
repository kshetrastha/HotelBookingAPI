using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.RoomFacilitiesList
{
    public class RoomFacilitiesListQueryHandler : IRequestHandler<RoomFacilitiesListQuery, ResponseModel<List<HotelRoomFacilitiesDto>>>
    {
        private readonly IRepositoryManager _repository;

        public RoomFacilitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<HotelRoomFacilitiesDto>>> Handle(RoomFacilitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.hotelRoomFacilitiesRepository.GetList(request);
                data.Where(x => x.HotelRoomTypeId == new Guid()).ToList().ForEach(i => i.HotelRoomTypeId = request.RoomTypeId);
                return new ResponseModel<List<HotelRoomFacilitiesDto>>()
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
