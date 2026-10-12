using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountyCities
{
    public class GetCountyCitiesQueryHandler : IRequestHandler<GetCountyCitiesQuery, ResponseModel<CitiesPaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetCountyCitiesQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<CitiesPaginationDto>> Handle(GetCountyCitiesQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetCitiesPaginted(request);
            return new ResponseModel<CitiesPaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
