using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList
{
    public class GetMasterRoomTypeListQueryHandler : IRequestHandler<GetMasterRoomTypeListQuery, ResponseModel<RoomTypePaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetMasterRoomTypeListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomTypePaginationDto>> Handle(GetMasterRoomTypeListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.roomTypeRepository.GetListAsync(request);
                return new ResponseModel<RoomTypePaginationDto>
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
