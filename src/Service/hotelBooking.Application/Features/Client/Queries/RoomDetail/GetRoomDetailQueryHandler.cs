using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.RoomDetail
{
    public class GetRoomDetailQueryHandler : IRequestHandler<GetRoomDetailQuery, ResponseModel<RoomDetailSearchDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetRoomDetailQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<RoomDetailSearchDto>> Handle(GetRoomDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.hotelSearchService.GetDetail(request);
            return new ResponseModel<RoomDetailSearchDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
