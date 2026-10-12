using Application.Helpers;
using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.HotelRestriction;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class HotelRestrictionRepository : IHotelRestrictionService
    {
        private readonly IClientService _client;
        public HotelRestrictionRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(HotelRestrictionCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/Restriction/Create", model);
            return data;
        }
        public async Task<ResponseModel<List<HotelRestrictionDetailModel>>> GetList(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelRestrictionDetailModel>>>($"Hotel/Restriction/GetList?RatePlanId={ratePlanId}");
            return data;
        }  
        public async Task<HotelRestrictionDetailModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<HotelRestrictionDetailModel>>($"Hotel/Restriction/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(UpdateHotelRestrictionModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Restriction/Update", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/Restriction/Delete?Id={Id}");
            return data;
        }
        public async Task<List<HotelRestrictionDetailModel>> EditSelected(List<Guid> Ids)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelRestrictionDetailModel>>>($"Hotel/Restriction/GetListDetail?{Ids.CommaSeperatedIds()}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> UpdateList(UpdateRestrictionListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Restriction/UpdateList", model);
            return data;
        }
    }
} 
