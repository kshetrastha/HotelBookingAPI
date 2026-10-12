using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.PopularLandmarkList
{
    public class GetPopularLandmarkListQueryHandler : IRequestHandler<GetPopularLandmarkListQuery, ResponseModel<List<PopularLandmarkDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetPopularLandmarkListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<PopularLandmarkDto>>> Handle(GetPopularLandmarkListQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.popularLandmarkRepository.GetList(request);
            return new ResponseModel<List<PopularLandmarkDto>>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
