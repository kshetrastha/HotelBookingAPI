using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList
{
    public class GetRoomAttributeListQueryHandler : IRequestHandler<GetRoomAttributeListQuery, ResponseModel<RoomAttributePaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomAttributeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomAttributePaginationDto>> Handle(GetRoomAttributeListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.roomAttributeRepository.GetListAsync(request);
            return new ResponseModel<RoomAttributePaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched successfully."
            };
        }
    }
}
