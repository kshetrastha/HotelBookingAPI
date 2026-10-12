using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.GuideAndTips.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetTourById
{
    public class GetTourByIdQueryHandler : IRequestHandler<GetTourByIdQuery, ResponseModel<TourGuideDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetTourByIdQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<TourGuideDto>> Handle(GetTourByIdQuery request, CancellationToken cancellationToken)
        {
            var tour = await _repository.tourGuideRepository.GetDetail(request);
            return new ResponseModel<TourGuideDto>
            {
                Data = tour,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
