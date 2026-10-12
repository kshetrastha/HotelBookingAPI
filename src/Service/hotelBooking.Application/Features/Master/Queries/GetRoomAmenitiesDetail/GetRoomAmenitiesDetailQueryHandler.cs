using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesDetail
{
    public class GetRoomAmenitiesDetailQueryHandler : IRequestHandler<GetRoomAmenitiesDetailQuery, ResponseModel<RoomAmenitiesDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRoomAmenitiesDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomAmenitiesDto>> Handle(GetRoomAmenitiesDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomAmenitiesRepository.GetDetails(request);
            return new ResponseModel<RoomAmenitiesDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
