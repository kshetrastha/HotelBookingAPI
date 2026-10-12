using Application.Interface.Common;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.CountryGroup;

namespace Application.Interface.SuperAdmin.Hotel
{
    public interface ICountryGroupServicecs:ITransientService
    {
        Task<CountryGroupPaginationModel> GetList(CountryGroupPaginationModel model);
        Task<List<RegionDropdownModel>> GetCountryDropdown();
        Task<ResponseModel<string>> Create(CountryGroupCreateModel model);
        Task<ResponseModel<string>> Update(UpdateCountryGroupDto model);
        Task<ResponseModel<string>> Delete(UpdateCountryGroupDto model);
        Task<CountryGroupModel> GetDetail(Guid GroupNameId);

    }
}