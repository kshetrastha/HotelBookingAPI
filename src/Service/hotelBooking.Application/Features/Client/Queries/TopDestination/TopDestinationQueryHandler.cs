using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Client.Queries.TopDestination
{
    public class TopDestinationQueryHandler : IRequestHandler<TopDestinationQuery, ResponseModel<List<TopDestinationDto>>>
    {
        private readonly IRepositoryManager _repository;

        public TopDestinationQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<TopDestinationDto>>> Handle(TopDestinationQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.popularDestinationRepository.GetTopDestination(request.Origin);
            return new ResponseModel<List<TopDestinationDto>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
