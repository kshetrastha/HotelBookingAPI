using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.CountryGroup;

namespace Application.Repository.SuperAdmin.Hotel.CountryGroup
{
    public class CountryGroupRepository : ICountryGroupServicecs
    {
        private readonly IClientService _client;

        public CountryGroupRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<CountryGroupPaginationModel> GetList(CountryGroupPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<CountryGroupPaginationModel>>($"Hotel/CountryGroup/GetAll", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<List<RegionDropdownModel>> GetCountryDropdown()
        {
            var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"Region/GetAllCountryList");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Create(CountryGroupCreateModel model)
        {
            try
            {
                var data = await _client.PostAsync<ResponseModel<string>>("Hotel/CountryGroup/Create", model);
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<CountryGroupModel> GetDetail(Guid GroupNameId)
        {
            var data = await _client.GetAsync<ResponseModel<CountryGroupModel>>($"Hotel/CountryGroup/GetDetail?GroupNameId={GroupNameId}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(UpdateCountryGroupDto model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/CountryGroup/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(UpdateCountryGroupDto model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/CountryGroup/Delete", model);
            return data;
        }
    }
}
