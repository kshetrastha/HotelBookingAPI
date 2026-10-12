using Application.Interface;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.Common;
using Application.Models.SuperAdmin.Transfer.TransferZone;
using Microsoft.AspNetCore.Mvc.Rendering;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace Application.Repository.SuperAdmin.Transfer;

public class TransferZoneService : ITransferZoneService
{
    private readonly IClientService _client;

    public TransferZoneService(IClientService client)
    {
        _client = client;
    }

    public async Task<TransferZonePaginationModel> GetList(TransferZonePaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<TransferZonePaginationModel>>("TransferZone/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<TransferZoneDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferZoneDto>>($"TransferZone/Detail?Id={Id}");
        return data.Data;
    }
    public async Task<ResponseModel<string>> Create(TransferZoneCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("TransferZone/Create", model);
        return data;
    }

    public async Task<ResponseModel<string>> Update(TransferZoneUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("TransferZone/Update", model);
        return data;
    }

    public async Task<List<SelectListItem>> Dropdown(int cityId, string? Keyword)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelDropdownModel>>>($"TransferZone/Dropdown?Id={cityId}&Keyword={Keyword}");
        var selectListItem = data.Data.Select(x => new SelectListItem() { Value = x.Id.ToString(), Text = x.Name.ToString() }).ToList();
        return selectListItem;
    }
}
