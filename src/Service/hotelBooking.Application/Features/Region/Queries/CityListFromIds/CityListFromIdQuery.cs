using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Region.Queries.CityFromCountry;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.CityListFromIds;
public class CityListFromIdQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
{
    public List<int> CityId { get; set; }
}

public class CityListFromIdQueryHandler : IRequestHandler<CityListFromIdQuery, ResponseModel<List<RegionDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public CityListFromIdQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(CityListFromIdQuery request, CancellationToken cancellationToken)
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