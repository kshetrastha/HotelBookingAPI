using Application.Interface;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.PackageMaster.VehicleType;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Repository.SuperAdmin.PackageMaster;

public class VehicleTypeService : IVehicleTypeService
{
    private readonly IClientService _client;
    public VehicleTypeService(IClientService client)
    {
        _client = client;
    }

    public async Task<VehicleTypePaginationModel> GetAll(VehicleTypePaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<VehicleTypePaginationModel>>("Master/VehicleType/GetList", model);
        if (data.Succeeded)
            return data.Data;
        return model;
    }

    public async Task<ResponseModel<string>> Create(VehicleTypeDto model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Master/VehicleType/Create", model);
        return data;
    }

    public async Task<VehicleTypeDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<VehicleTypeDto>>($"Master/VehicleType/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> Update(VehicleTypeDto model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("Master/VehicleType/Update", model);
        return data;
    }

    public async Task<ResponseModel<string>> Delete(Guid Id)
    {
        var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/VehicleType/Delete?Id={Id}");
        return data;
    }

    public async Task<List<SelectListItem>> Dropdown(string? Keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"Master/VehicleType/Dropdown?Keyword={Keyword}");
        var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
        return selectListItem;
    }
}
