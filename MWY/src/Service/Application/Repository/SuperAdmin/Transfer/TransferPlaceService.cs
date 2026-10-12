using Application.Interface;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Transfer.TransferPlace;
using System.Reflection;

namespace Application.Repository.SuperAdmin.Transfer;

public class TransferPlaceService : ITransferPlaceService
{
    private readonly IClientService _client;

    public TransferPlaceService(IClientService client)
    {
        _client = client;
    }

    public async Task<TransferPlacePaginationModel> GetList(TransferPlacePaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<TransferPlacePaginationModel>>("TransferPlace/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<TransferPlaceDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferPlaceDto>>($"TransferPlace/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> Delete(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<string>>($"TransferPlace/Delete?Id={Id}");
        return data;
    }

    public async Task<ResponseModel<string>> Create(TransferPlaceCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("TransferPlace/Create", model);
        return data;
    }

    public async Task<ResponseModel<string>> Update(TransferPlaceUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("TransferPlace/Update", model);
        return data;
    }

    public async Task<List<HotelDropdownModel>> Dropdown(int cityId, string? Keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"TransferPlace/Dropdown?CityId={cityId}&Keyword={Keyword}");
        if (data.Succeeded)
        {
            return data.Data;
        }
        return new List<HotelDropdownModel>();
    }

    public async Task<List<RegionDropdownModel>> GetCityDropdown(string? Keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<RegionDropdownModel>>>($"TransferPlace/CityDropdown?Keyword={Keyword}");
        return data.Data;
    }
}
