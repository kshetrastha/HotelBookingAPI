using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour
{
    public class GetPaginatedTourQueryHandler : IRequestHandler<GetPaginatedTourQuery, ResponseModel<TourPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetPaginatedTourQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<TourPaginationModel>> Handle(GetPaginatedTourQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.tourGuideRepository.GetList(request);
            return new ResponseModel<TourPaginationModel>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
