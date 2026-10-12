using Application.Interface;
using Application.Interface.SuperAdmin.Master;
using Application.Models.Common;
using Application.Models.SuperAdmin.Master.PhotoCategory;

namespace Application.Repository.SuperAdmin.Master.PhotoCategory
{
    public class PhotoCategoryRepository : IPhotoCategoryService
    {
        private readonly IClientService _client;
        public PhotoCategoryRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<string>> Create(PhotoCategoryCreateModel model)
        {
            var data = await _client.PostAsync<ResponseModel<string>>("Master/PhotoCategory/Create", model);
            return data;
        }

        public async Task<ResponseModel<string>> Delete(Guid Id)
        {
            var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/PhotoCategory/Delete?Id={Id}");
            return data;
        }

        public async Task<PhotoCategoryPaginationModel> GetAll(PhotoCategoryPaginationModel model)
        {
            var data = await _client.PostAsync<ResponseModel<PhotoCategoryPaginationModel>>("Master/PhotoCategory/GetList", model);
            if (data.Succeeded)
            {
                return data.Data;
            }
            return model;
        }

        public async Task<PhotoCategoryDto> GetDetail(Guid Id)
        {
            var data = await _client.GetAsync<ResponseModel<PhotoCategoryDto>>($"Master/PhotoCategory/GetDetail?Id={Id}");
            return data.Data;
        }

        public async Task<ResponseModel<string>> Update(PhotoCategoryUpdateModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>("Master/PhotoCategory/Update", model);
            return data;
        }
    }
}
