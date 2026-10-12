using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.Amenities;

namespace Application.Repository.SuperAdmin.Master.Amenities
{
    public class AmenitiesRepository : IAmenitiesService
    {
        private readonly IClientService _client;
        public AmenitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> CreateAmenities(AmenitiesCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/Amenities/Create", model);
            return data;
        }
        public async Task<ResponseModel<string>> UpdateAmenities(AmenitiesUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/Amenities/Update", model);
            return data;
        }
        public async Task<AmenitiesDto> GetAmenitiesById(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<AmenitiesDto>>($"Master/Amenities/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<AmenitiesPaginationModel> GetAllAmenities(AmenitiesPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<AmenitiesPaginationModel>>("Master/Amenities/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<ResponseModel<string>> DeleteAmenities(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/Amenities/Delete?Id={Id}");
            return data;
        }
    }
}
