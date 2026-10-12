using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetAllCountry
{
    public class GetAllCountriesDropdownQueryHandler : IRequestHandler<GetAllCountriesDropdownQuery, ResponseModel<List<RegionDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetAllCountriesDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(GetAllCountriesDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetAllCountriesDropdown(request);
            return new ResponseModel<List<RegionDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
