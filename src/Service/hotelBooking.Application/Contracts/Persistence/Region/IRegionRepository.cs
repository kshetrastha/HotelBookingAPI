using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Region.Command.AddUpdateCity;
using hotelBooking.Application.Features.Region.Command.AddUpdateCountry;
using hotelBooking.Application.Features.Region.Command.AddUpdateState;
using hotelBooking.Application.Features.Region.Command.EnableCountryForTp;
using hotelBooking.Application.Features.Region.Queries.CityFromCountry;
using hotelBooking.Application.Features.Region.Queries.CityListFromIds;
using hotelBooking.Application.Features.Region.Queries.GetAllCountry;
using hotelBooking.Application.Features.Region.Queries.GetCityDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountriesDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountryState;
using hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto;
using hotelBooking.Application.Features.Region.Queries.GetStateDropdown;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.Region
{
    public interface IRegionRepository
    {
        Task<List<RegionDropdownModel>> GetCountriesDropdown(GetCountriesDropdownQuery model);
        Task<List<RegionDropdownModel>> GetCountriesDropdown();
        Task<List<RegionDropdownModel>> GetAllCountriesDropdown(GetAllCountriesDropdownQuery model);
        Task<List<RegionDropdownModel>> GetStateDropdown(GetStateDropdownQuery model);
        Task<List<RegionDropdownModel>> GetCityDropdown(GetCityDropdownQuery model);
        Task<List<RegionDropdownModel>> GetCityDropdown(CityFromCountryQuery model);
        Task<List<RegionDropdownModel>> GetCityDropdown(CityListFromIdQuery model);

        Task<CountriesPaginationModel> GetCountryPaginted(GetCountriesPagedQuery model);
        Task<CitiesPaginationDto> GetCitiesPaginted(GetCountyCitiesQuery model);
        Task<StatePaginationDto> GetStatesPaginted(GetCountryStateQuery model);

        Task<ResponseModel<string>> AddUpdateCountry(AddUpdateCountryCommand request);
        Task<ResponseModel<string>> AddUpdateCity(AddUpdateCityCommand request);
        Task<ResponseModel<string>> AddUpdateState(AddUpdateStateCommand request);
        Task<CountryDetailDto> GetCountryById(int id);
        Task<List<City>> GetAllCitybyCountryCode(string CountryCode);
        Task UpdateCity(City entity);
        Task AddCity(City entity);
        Task<City?> getCityByName(string CityName);
        /// <summary>Travel Prologue city ids (City.TravelAffiliatesId) of the cities with this name.</summary>
        Task<List<int>> GetTravelAffiliateCityIds(string cityName);
        Task<ResponseModel<string>> EnableDisableTravelPrologueCountry(EnableCountryForTpCommand command);
    }
}
