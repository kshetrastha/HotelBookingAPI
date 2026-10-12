using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountriesDropdown
{
    public class GetCountriesDropdownQueryHandler : IRequestHandler<GetCountriesDropdownQuery,ResponseModel<List<RegionDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetCountriesDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(GetCountriesDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetCountriesDropdown(request);
            return new ResponseModel<List<RegionDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
