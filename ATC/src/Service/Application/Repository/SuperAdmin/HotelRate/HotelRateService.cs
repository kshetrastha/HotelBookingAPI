using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.Chargeables;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using System.Reflection;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class HotelRateService : IHotelRateService
    {
        private readonly IClientService _client;

        public HotelRateService(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(RatePlanModal model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/RatePlan/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> UpdateRate(RatePlanUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/RatePlan/Update", model);
            return data;
        }

        public async Task<List<RatePlanListModel>> GetAll(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<RatePlanListModel>>>($"Hotel/RatePlan/GetList?HotelDetailsId={hotelId}");
            return data.Data;
        }

        public async Task<RatePlanDetailModel> GetDetail(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<RatePlanDetailModel>>($"Hotel/RatePlan/GetDetail?RatePlanId={ratePlanId}");
            return data.Data;
        }

        public async Task<ResponseModel<List<RatesDetailModel>>> GetList(RatesDetailSearchModel model)
        {
            var data = await _client.GetAsync<ResponseModel<List<RatesDetailModel>>>($"Hotel/Rate/GetList?RatePlanId={model.RatePlanId}" +
                $"&RoomTypeId={model.RoomTypeId}&StartDate={model.StartDate}&EndDate={model.EndDate}");
            return data;
        }

        public async Task<ResponseModel<string>> UpdateRateDetail(RatesDetailModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/Rate/UpdateRate", model);
            return data;
        }

        public async Task<ResponseModel<List<ChargeablesDto>>> GetChargeables(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<List<ChargeablesDto>>>($"Hotel/Rate/Chargeables/GetList?RatePlanId={ratePlanId}");
            return data;
        }

        public async Task<ResponseModel<ChargeablesAddUpdateModel>> GetChargeableDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<ChargeablesAddUpdateModel>>($"Hotel/Rate/Chargeables/GetDetail?Id={Id}");
            return data;
        }

        public async Task<ResponseModel<string>> AddUpdateChargeable(ChargeablesAddUpdateModel model)
        {
            ResponseModel<string> data = new();
            if (model.Id == new Guid())
                data = await _client.PostAsync<ResponseModel<string>>($"Hotel/Rate/Chargeables/Create", model);
            else
                data = await _client.PutAsync<ResponseModel<string>>($"Hotel/Rate/Chargeables/Update", model);
            return data;
        }

        public async Task<ResponseModel<string>> DeleteChargeables(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/Rate/Chargeables/Delete?Id={Id}");
            return data;
        }

        public async Task<List<HotelDropdownModel>> GetList(Guid HotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/HotelRoomType/GetSelectedRoomType?HotelId={HotelId}");
            return data.Data;
        }

        public async Task<List<HotelDropdownModel>> ChildAgeDropdown(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/GetChildAgeDropdown?HotelId={hotelId}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> AddMealType(UpdateMealPlanModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Rate/MealPlan/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> AddExtraBed(UpdateExtraBedModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Rate/ExtraBed/Update", model);
            return data;
        }
    }
}
