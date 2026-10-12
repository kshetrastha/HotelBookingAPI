using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountriesPaged
{
    public class GetCountriesPagedQueryHandler : IRequestHandler<GetCountriesPagedQuery, ResponseModel<CountriesPaginationModel>>
    {
        private readonly IRepositoryManager _repository;

        public GetCountriesPagedQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<CountriesPaginationModel>> Handle(GetCountriesPagedQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetCountryPaginted(request);
            return new ResponseModel<CountriesPaginationModel>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };   
        }
    }
}
