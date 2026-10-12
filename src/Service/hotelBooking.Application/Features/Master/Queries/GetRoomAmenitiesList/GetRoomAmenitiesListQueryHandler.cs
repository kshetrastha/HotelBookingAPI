using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Master.Queries.GetRoomAmenitiesList
{
    public class GetRoomAmenitiesListQueryHandler : IRequestHandler<GetRoomAmenitiesListQuery, ResponseModel<RoomAmenitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;
        public GetRoomAmenitiesListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<RoomAmenitiesPaginationDto>> Handle(GetRoomAmenitiesListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var data = await _repository.roomAmenitiesRepository.GetListAsync(request);
                return new ResponseModel<RoomAmenitiesPaginationDto>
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
