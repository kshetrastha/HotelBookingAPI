using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCityDropdown
{
    public class GetCityDropdownQueryHandler : IRequestHandler<GetCityDropdownQuery, ResponseModel<List<RegionDropdownModel>>>
    {
        private readonly IRepositoryManager _repository;

        public GetCityDropdownQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(GetCityDropdownQuery request, CancellationToken cancellationToken)
        {
            var data = await _repository.regionRepository.GetCityDropdown(request);
            return new ResponseModel<List<RegionDropdownModel>>()
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
