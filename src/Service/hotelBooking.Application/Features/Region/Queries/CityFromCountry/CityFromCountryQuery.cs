using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.CityFromCountry;
public class CityFromCountryQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
{
    public int CountryId { get; set; }
    public string? Keyword { get; set; }
    public int? CityId { get; set; }
}

public class CityFromCountryQueryHandler : IRequestHandler<CityFromCountryQuery, ResponseModel<List<RegionDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public CityFromCountryQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(CityFromCountryQuery request, CancellationToken cancellationToken)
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