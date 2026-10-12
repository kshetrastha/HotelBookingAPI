using Application.Interface;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.PackageMaster.SubCategory;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.SuperAdmin.PackageMaster;

public class SubCategoryService : ISubCategoryService
{
    private readonly IClientService _client;
    public SubCategoryService(IClientService client)
    {
        _client = client;
    }

    public async Task<SubCategoryPaginationModel> GetAll(SubCategoryPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<SubCategoryPaginationModel>>("Master/SubCategory/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Create(SubCategoryCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Master/SubCategory/Create", model);
        return data;
    }

    public async Task<SubCategoryDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<SubCategoryDto>>($"Master/SubCategory/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> Update(SubCategoryUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("Master/SubCategory/Update", model);
        return data;
    }

    public async Task<ResponseModel<string>> Delete(Guid Id)
    {
        var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/SubCategory/Delete?Id={Id}");
        return data;
    }

    public async Task<List<SelectListItem>> GetCategory(string keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/Category/GetDropdown?Keyword={keyword}");
        var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
        return selectListItem;
    }

    public async Task<List<SelectListItem>> GetSubCategory(Guid categoryId,string keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/SubCategory/Dropdown?Id={categoryId}&Keyword={keyword}");
        var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
        return selectListItem;
    }
}
