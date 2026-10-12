using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAttributeDetail
{
    public class GetRoomAttributeDetailQueryHandler : IRequestHandler<GetRoomAttributeDetailQuery, ResponseModel<RoomAttributeDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomAttributeDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomAttributeDto>> Handle(GetRoomAttributeDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomAttributeRepository.GetDetails(request);
            return new ResponseModel<RoomAttributeDto>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
