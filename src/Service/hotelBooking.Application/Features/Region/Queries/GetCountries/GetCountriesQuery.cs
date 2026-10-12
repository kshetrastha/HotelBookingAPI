using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Region.Queries.GetCountries;
public class GetCountriesQuery : IRequest<ResponseModel<List<RegionDropdownModel>>>
{
}

public class GetCountriesQueryHandler : IRequestHandler<GetCountriesQuery, ResponseModel<List<RegionDropdownModel>>>
{
    private readonly IRepositoryManager _repository;

    public GetCountriesQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<List<RegionDropdownModel>>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.regionRepository.GetCountriesDropdown();
        return new ResponseModel<List<RegionDropdownModel>>()
        {
            Data = data,
            Succeeded = true,
            Message = "Fetched Successfully."
        };
    }
}
