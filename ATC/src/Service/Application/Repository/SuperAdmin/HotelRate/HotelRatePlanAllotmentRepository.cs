using Application.Interface;
using Application.Interface.SuperAdmin.Hotel;
using Application.Interface.SuperAdmin.HotelRate;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRate.Allotment;
using Application.Models.SuperAdmin.HotelRate.RatePlan;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory;

namespace Application.Repository.SuperAdmin.HotelRate
{
    public class HotelRatePlanAllotmentRepository : IHotelRatePlanAllotmentService
    {
        private readonly IClientService _client;

        public HotelRatePlanAllotmentRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> UpdateRateAllotment(RatPlaneAllotmentUpdateModel model)
        {
            ResponseModel<string> response = new ResponseModel<string>();
            if (model.TopupAllotment)
                response = await _client.PutAsync<ResponseModel<string>>($"Hotel/Allotment/TopUp", model);
            else
            {
                response = await _client.PutAsync<ResponseModel<string>>($"Hotel/Allotment/Update", model);
            }
            return response;

        }
        public async Task<List<InventoryDtoForAllotment>> GetListForAllotment(Guid hotelId, Guid ratePlanId, Guid RoomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<List<InventoryDtoForAllotment>>>
                ($"Hotel/Inventory/GetListForRate?HotelId={hotelId}&RatePlanId={ratePlanId}&RoomTypeId={RoomTypeId}");
            return data.Data;

        }

        public async Task<RatePlaneAllotmentDetail> GetDetail(Guid ratePlanId)
        {
            var data = await _client.GetAsync<ResponseModel<RatePlaneAllotmentDetail>>($"Hotel/RatePlan/GetDetail?RatePlanId={ratePlanId}");
            return data.Data;
        }
        public async Task<ResponseModel<List<AllotmentDetailModel>>> GetList(RatesDetailSearchModel model)
        {
            var data = await _client.GetAsync<ResponseModel<List<AllotmentDetailModel>>>($"Hotel/Allotment/GetDetail?RatePlanId={model.RatePlanId}" +
                $"&RoomTypeId={model.RoomTypeId}&StartDate={model.StartDate}&EndDate={model.EndDate}");
            return data;
        }

        public async Task<ResponseModel<string>> UpdateAllotment(AllotmentDetailModel model)
        {
            try
            {
                var data = await _client.PutAsync<ResponseModel<string>>("Hotel/Allotment/UpdateSingle", model);
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
