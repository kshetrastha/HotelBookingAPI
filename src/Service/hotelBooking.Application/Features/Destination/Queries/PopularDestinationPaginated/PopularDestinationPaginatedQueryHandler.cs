using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated
{
    public class PopularDestinationPaginatedQueryHandler : IRequestHandler<PopularDestinationPaginatedQuery, ResponseModel<PopularDestinationPaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public PopularDestinationPaginatedQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<PopularDestinationPaginationDto>> Handle(PopularDestinationPaginatedQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.popularDestinationRepository.GetListAsync(request);
            return new ResponseModel<PopularDestinationPaginationDto>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
