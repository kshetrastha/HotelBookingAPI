using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Master.MealType;
using Application.Models.SuperAdmin.Master.Property;

namespace Application.Repository.SuperAdmin.Master.MealType
{
    public class MealTypeRepository : IMealTypeService
    {
        private readonly IClientService _client;
        public MealTypeRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<MealTypePaginationModel> GetAllMealType(MealTypePaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<MealTypePaginationModel>>("Master/MealType/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }
        public async Task<ResponseModel<string>> Create(MealTypeCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/MealType/Create", model);
            return data;
        }
        public async Task<MealTypeDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<MealTypeDto>>($"Master/MealType/GetDetail?Id={Id}");
            return data.Data;
        }
        public async Task<ResponseModel<string>> Update(MealTypeUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/MealType/Update", model);
            return data;
        }
        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/MealType/Delete?Id={Id}");
            return data;
        } 
        public async Task<List<HotelDropdownModel>> MealDropdown()
        {
            try
            {
                var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/MealType/GetDropdown");
                return data.Data;
            }
            catch (Exception ex)
            {
                throw;
            }
           
        }

    }
}
