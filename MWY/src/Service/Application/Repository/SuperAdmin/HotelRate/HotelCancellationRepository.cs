using Application.Helpers;
using Application.Interface;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.HotelRate.Cancellation;
using Application.Models.SuperAdmin.HotelRate.RatePlan;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class HotelCancellationRepository : IHotelCancellationService
    {
        private readonly IClientService _client;

        public HotelCancellationRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<List<HotelDropdownModel>> GetRoomTypeList(Guid hotelId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Hotel/HotelRoomType/GetSelectedRoomType?HotelId={hotelId}");
            return data.Data;
        }
        public async Task<List<HotelDropdownModel>> GetPolicyList()
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>("Master/CancellationPolicy/GetAll");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Create(CreateHotelCancellationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Hotel/CancellationPolicy/Create", model);
            return data;
        }
        public async Task<ResponseModel<List<HotelCancellationDetailModel>>> GetAllList(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelCancellationDetailModel>>>($"Hotel/CancellationPolicy/GetList?RatePlanId={ratePlanId}");
            return data;
        }
        public async Task<HotelCancellationDetailModel> GetDetailById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<HotelCancellationDetailModel>>($"Hotel/CancellationPolicy/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<List<HotelCancellationDetailModel>> GetDetailListById(List<Guid> Ids)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelCancellationDetailModel>>>($"Hotel/CancellationPolicy/GetListDetail?{Ids.CommaSeperatedIds()}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(HotelCancellationUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/CancellationPolicy/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> UpdateList(HotelCancellationSelectedUpdateModel model)
        {

            var data = await _client.PutAsync<ResponseModel<string>>("Hotel/CancellationPolicy/UpdateList", model);
            return data;

        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Hotel/CancellationPolicy/Delete?Id={Id}");
            return data;
        }
        public async Task<ResponseModel<string>> OverrideCancellationUpdate(OverrideCancellationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>($"Hotel/CancellationPolicy/OverrideCancellation", model);
            return data;
        }
        public async Task<ResponseModel<HotelCancellationDetailModel>> CheckPolicy(Guid PolicyId)
        {
            var data = await _client.GetAsync<ResponseModel<HotelCancellationDetailModel>>($"Hotel/CancellationPolicy/CheckCancellationPolicy?PolicyId={PolicyId}");
            return data;
        }

    }
}
