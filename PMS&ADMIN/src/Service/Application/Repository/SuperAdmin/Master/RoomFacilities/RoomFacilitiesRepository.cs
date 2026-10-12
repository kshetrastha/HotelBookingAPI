using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomFacilities;

namespace Application.Repository.SuperAdmin.Master.RoomFacilities
{
    public class RoomFacilitiesRepository : IRoomFacilitiesService
    {
        private readonly IClientService _client;
        public RoomFacilitiesRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<string>> Create(RoomFacilitiesCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RoomFacilities/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RoomFacilities/Delete?Id={Id}");
            return data;
        }

        public async Task<RoomFacilitiesPaginationModel> GetAll(RoomFacilitiesPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RoomFacilitiesPaginationModel>>("Master/RoomFacilities/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<RoomFacilitiesDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoomFacilitiesDto>>($"Master/RoomFacilities/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(RoomFacilitiesUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/RoomFacilities/Update", model);
            return data;
        }
    }
}
