using Application.Interface;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.Category;

namespace Application.Repository.SuperAdmin.PackageMaster;

public class CategoryService : ICategoryService
{
    private readonly IClientService _client;
    public CategoryService(IClientService client)
    {
        _client = client;
    }

    public async Task<CategoryPaginationModel> GetAll(CategoryPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<CategoryPaginationModel>>("Master/Category/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Create(CategoryCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Master/Category/Create", model);
        return data;
    }

    public async Task<CategoryDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<CategoryDto>>($"Master/Category/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> Update(CategoryUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("Master/Category/Update", model);
        return data;
    }

    public async Task<ResponseModel<string>> Delete(Guid Id)
    {
        var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/Category/Delete?Id={Id}");
        return data;
    }
}
