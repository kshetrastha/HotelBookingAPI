using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesDetail
{
    public class GetRoomFacilitiesDetailQueryHandler : IRequestHandler<GetRoomFacilitiesDetailQuery, ResponseModel<RoomFacilitiesDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomFacilitiesDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomFacilitiesDto>> Handle(GetRoomFacilitiesDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomFacilitiesRepository.GetDetails(request);
            return new ResponseModel<RoomFacilitiesDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
