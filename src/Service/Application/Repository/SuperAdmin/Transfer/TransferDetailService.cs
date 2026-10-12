using Application.Interface;
using Application.Interface.SuperAdmin.Transfer;
using Application.Models.Common;
using Application.Models.SuperAdmin.Hotel.HotelModel;
using Application.Models.SuperAdmin.Transfer.TransferCancellation;
using Application.Models.SuperAdmin.Transfer.TransferDetail;
using Application.Models.SuperAdmin.Transfer.TransferPrice;

namespace Application.Repository.SuperAdmin.Transfer;

public class TransferDetailService : ITransferDetailService
{
    private readonly IClientService _client;

    public TransferDetailService(IClientService client)
    {
        _client = client;
    }

    public async Task<ResponseModel<string>> Create(TransferDetailCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("TransferDetail/Create", model);
        return data;
    }

    public async Task<TransferDetailDto> GetDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferDetailDto>>($"TransferDetail/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<TransferDetailPaginationModel> GetList(TransferDetailPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<TransferDetailPaginationModel>>("TransferDetail/GetList", model);
        if (data.Succeeded)
        {
            return data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Update(TransferDetailUpdateModel model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("TransferDetail/Update", model);
        return data;
    }

    public async Task<List<TransferVehicleTypeDto>> VehicleList(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<TransferVehicleTypeDto>>>($"TransferDetail/VehicleList?Id={Id}");
        return data.Data;
    }

    #region Cancellation
    public async Task<List<TransferCancellationDto>> CancellationList(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<TransferCancellationDto>>>($"TransferDetail/Cancellation/List?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CreateCancellation(TransferCancellationCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("TransferDetail/Cancellation/Create", model);
        return data;
    }

    public async Task<ResponseModel<string>> UpdateCancellation(TransferCancellationDto model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("TransferDetail/Cancellation/Update", model);
        return data;
    }

    public async Task<TransferCancellationDto> CancellationDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferCancellationDto>>($"TransferDetail/Cancellation/Detail?Id={Id}");
        return data.Data;
    }
    #endregion

    #region Images
    public async Task<List<FileDetailModel>> GetFiles(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<List<FileDetailModel>>>($"Media/FileList?TargetId={Id}");
        return data.Data;
    }
    #endregion

    #region Price
    public async Task<ResponseModel<string>> CreatePrice(TransferDetailPriceCreateModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("TransferDetail/Price/Create", model);
        return data;
    }

    public async Task<TransferPriceWithVehicleTypeDto> PriceDetail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferPriceWithVehicleTypeDto>>($"TransferDetail/Price/Detail?Id={Id}");
        return data.Data;
    }

    public async Task<TransferPriceDetailListDto> PriceList(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferPriceDetailListDto>>($"TransferDetail/Price/List?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> UpdatePrice(TransferPriceDetailDto model)
    {
        var data = await _client.PutAsync<ResponseModel<string>>("TransferDetail/Price/Update", model);
        return data;
    }

    #endregion
}
