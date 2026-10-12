using Application.Interface;
using Application.Interface.SuperAdmin.PackageMaster;
using Application.Models.Common;
using Application.Models.SuperAdmin.PackageMaster.Activity;

namespace Application.Repository.SuperAdmin.PackageMaster;

public class ActivityService : IActivityService
{
    private readonly IClientService _client;
    public ActivityService(IClientService client)
    {
        _client = client;
    }

    public async Task<ActivityPaginationModel> GetAll(ActivityPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<ActivityPaginationModel>>("Master/Activities/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Create(ActivityCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Master/Activities/Create", model);
        return data;
    }

    public async Task<ActivityDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<ActivityDto>>($"Master/Activities/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> Update(ActivityUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("Master/Activities/Update", model);
        return data;
    }

    public async Task<ResponseModel<string>> Delete(Guid Id)
    {
        var data = await _client.DeleteAsync<ResponseModel<string>>($"Master/Activities/Delete?Id={Id}");
        return data;
    }
}
