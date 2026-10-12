using Application.Helpers;
using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using Application.Models.SuperAdmin.HotelRate.Surcharge;
using Microsoft.AspNetCore.Mvc;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class SurChargeRepository : ISurChargeService
    {
        private readonly IClientService _client;

        public SurChargeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<List<HotelDropdownModel>> GetSurchargeDropdown()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/SurChargeType/GetDropdown");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Create(SurChargeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/SurCharge/Create", model);
            return data;
        }
        public async Task<SurChargeDetailModel> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<SurChargeDetailModel>>($"Hotel/SurCharge/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<List<SurChargeDetailModel>> GetAll(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<List<SurChargeDetailModel>>>($"Hotel/SurCharge/GetList?RatePlanId={ratePlanId}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(UpdateSurChargeModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/SurCharge/Update", model);
            return data;
        }  
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/SurCharge/Delete?Id={Id}");
            return data;
        }
        public async Task<List<SurChargeDetailModel>> GetDetailListById(List<Guid> Ids)
        {
            var data = await _client.GetAsync<ResponseModel<List<SurChargeDetailModel>>>($"Hotel/SurCharge/GetListDetail?{Ids.CommaSeperatedIds()}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> UpdateList(UpdateSurchargeListUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/SurCharge/UpdateList", model);
            return data;
        }
    }
}
