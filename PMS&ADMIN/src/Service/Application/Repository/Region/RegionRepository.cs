using Application.Interface;
using Application.Interface.Region;
using Application.Models.Common;
using Application.Models.SuperAdmin.Region.City;
using Application.Models.SuperAdmin.Region.Country;
using Application.Models.SuperAdmin.Region.State;
using System.Reflection;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Application.Repository.Region
{
    public class RegionRepository : IRegionService
    {
        private readonly IClientService _client;

        public RegionRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<List<RegionDropdownModel>> GetCountriesDropdown(string? keyword, int? countryId)
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/GetCountriesDropdown?Keyword={keyword}&countryId={countryId}");
            return data.Data;
        }

        public async Task<List<RegionDropdownModel>> GetCityDropdown(int? stateId, string? keyword, int? cityId)
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/GetCityDropdown?Keyword={keyword}&StateId={stateId}&cityId={cityId}");
            return data.Data;
        }
        public async Task<List<RegionDropdownModel>> GetCityFromCountry(int countryId, string? keyword, int? cityId)
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/CityFromCountry?Keyword={keyword}&countryId={countryId}");
            return data.Data;
        }

        public async Task<List<RegionDropdownModel>> CityListFromIds(List<int> Ids)
        {
            var data = await _client.PostAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/CityListFromId", new { CityId = Ids });
            return data.Data;
        }
        public async Task<List<RegionDropdownModel>> GetStateDropdown(int countryId, string? keyword, int? stateId)
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/GetStateDropdown?Keyword={keyword}&CountryId={countryId}&stateId={stateId}");
            return data.Data;
        }

        public async Task<CountryPaginationModel> GetCountryPaginated(CountryPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<CountryPaginationModel>>("Region/GetAllCountries", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<StatePaginationModel> GetStatePaginated(StatePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<StatePaginationModel>>("Region/GetAllStates", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<CityPaginationModel> GetCityPaginated(CityPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<CityPaginationModel>>("Region/GetAllCities", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> SaveCountry(CountryDetailModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Region/AddUpdateCountry", model);
            return data;
        }

        public async Task<ResponseModel<string>> SaveState(StateDetailModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Region/AddUpdateState", model);
            return data;
        }

        public async Task<ResponseModel<string>> SaveCity(CityDetailModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Region/AddUpdateCity", model);
            return data;
        }
        public async Task<ResponseModel<string>> EnableCountryForTp(CountryTpChangeModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Region/EnableCountryForTp", model);
            return data;
        }
    }
}
