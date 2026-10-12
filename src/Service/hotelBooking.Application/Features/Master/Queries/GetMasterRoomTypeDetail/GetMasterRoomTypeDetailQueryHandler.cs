using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeDetail
{
    public class GetMasterRoomTypeDetailQueryHandler : IRequestHandler<GetMasterRoomTypeDetailQuery, ResponseModel<RoomTypeDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMasterRoomTypeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomTypeDto>> Handle(GetMasterRoomTypeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomTypeRepository.GetDetails(request);
            return new ResponseModel<RoomTypeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
