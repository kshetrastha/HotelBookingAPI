using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountryState
{
    public class GetCountryStateQueryHandler : IRequestHandler<GetCountryStateQuery, ResponseModel<StatePaginationDto>>
    {
        private readonly IRepositoryManager _repository;

        public GetCountryStateQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<StatePaginationDto>> Handle(GetCountryStateQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetStatesPaginted(request);
            return new ResponseModel<StatePaginationDto>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }

    }
}
