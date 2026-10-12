using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomFacilitiesList
{
    public class GetRoomFacilitiesListQueryHandler : IRequestHandler<GetRoomFacilitiesListQuery, ResponseModel<RoomFacilitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRoomFacilitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomFacilitiesPaginationDto>> Handle(GetRoomFacilitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.roomFacilitiesRepository.GetListAsync(request);
                return new ResponseModel<RoomFacilitiesPaginationDto>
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
