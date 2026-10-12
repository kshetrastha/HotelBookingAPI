using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Region.City;
using Application.Models.SuperAdmin.Region.Country;
using Application.Models.SuperAdmin.Region.State;

namespace Application.Interface.Region
{
    public interface IRegionService : ITransientService
    {
        Task<List<RegionDropdownModel>> GetCountriesDropdown(string? Keyword, int? countryId);
        Task<List<RegionDropdownModel>> GetStateDropdown(int CountryId, string? Keyword, int? stateId);
        Task<List<RegionDropdownModel>> GetCityDropdown(int? stateId, string? Keyword, int? cityId);
        Task<List<RegionDropdownModel>> GetCityFromCountry(int countryId, string? keyword, int? cityId);
        Task<List<RegionDropdownModel>> CityListFromIds(List<int> Ids);

        Task<CountryPaginationModel> GetCountryPaginated(CountryPaginationModel model);
        Task<StatePaginationModel> GetStatePaginated(StatePaginationModel model);
        Task<CityPaginationModel> GetCityPaginated(CityPaginationModel model);

        Task<ResponseModel<string>> SaveCountry(CountryDetailModel model);
        Task<ResponseModel<string>> SaveState(StateDetailModel model);
        Task<ResponseModel<string>> SaveCity(CityDetailModel model);
        Task<ResponseModel<string>> EnableCountryForTp(CountryTpChangeModel model);
    }
}
