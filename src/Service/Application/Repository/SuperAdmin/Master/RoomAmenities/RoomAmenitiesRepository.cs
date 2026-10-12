using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.RoomAmenities;

namespace Application.Repository.SuperAdmin.Master.RoomAmenities
{
    public class RoomAmenitiesRepository : IRoomAmenitiesService
    {
        private readonly IClientService _client;
        public RoomAmenitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> Create(RoomAmenitiesCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/RoomAmenities/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/RoomAmenities/Delete?Id={Id}");
            return data;
        }

        public async Task<RoomAmenitiesPaginationModel> GetAll(RoomAmenitiesPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<RoomAmenitiesPaginationModel>>("Master/RoomAmenities/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<RoomAmenitiesDto> GetById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<RoomAmenitiesDto>>($"Master/RoomAmenities/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(RoomAmenitiesUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/RoomAmenities/Update", model);
            return data;
        }
    }
}
