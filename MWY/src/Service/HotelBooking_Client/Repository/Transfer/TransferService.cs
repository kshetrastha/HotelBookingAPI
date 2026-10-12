using HotelBooking_Client.Interface;
using HotelBooking_Client.Interface.Transfer;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.Models.Transfer;

namespace HotelBooking_Client.Repository.Transfer;

public class TransferService : ITransferService
{
    private readonly IClientService _client;

    public TransferService(IClientService client)
    {
        _client = client;
    }

    public async Task<TransferPaginationModel> GetList(TransferPaginationModel model)
    {
        var data = await _client.GetAsync<ResponseModel<TransferPaginationModel>>($"TransferSearch/GetList?PageNum={model.PageNum}" +
            $"&To={model.To}&CheckInTime={model.CheckInTime}&From={model.From}&Adult={model.Adult}&Child={model.Child}" +
            $"&CheckInDate={model.CheckInDate}");
        model.TotalRows = data.Data.TotalRows;
        model.DataList = data.Data.DataList;
        return model;
    }

    public async Task<TransferDetailModel> GetDetail(TransferDetailSearchModel model)
    {
        var data = await _client.PostAsync<ResponseModel<TransferDetailModel>>($"TransferSearch/Detail", model);
        data.Data.Child = model.Child;
        data.Data.Adult = model.Adult;
        data.Data.CheckInDate = model.CheckInDate;
        data.Data.From = model.From;
        data.Data.To = model.To;
        data.Data.FromName = model.FromName;
        data.Data.ToName = model.ToName;
        data.Data.CheckInTime = model.CheckInTime;
        return data.Data;
    }

    public async Task<TransferListModel> Detail(Guid Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferListModel>>($"TransferSearch/SingleDetail?Id={Id}");
        return data.Data;
    }

    public async Task<ResponseModel<string>> CreateBooking(TransferCheckoutModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"TransferSearch/Book", model);
        return data;
    }

    public async Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string BookingNumber)
    {
        var data = await _client.GetAsync<ResponseModel<CreateSenangPayModel>>($"TransferSearch/PaymentUrl?BookingNumber={BookingNumber}");
        return data;
    }

    public async Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"TransferSearch/CompleteBooking", model);
        return data;
    }

    public async Task<TransferBookingDetailModel> BookingDetail(string Id)
    {
        var data = await _client.GetAsync<ResponseModel<TransferBookingDetailModel>>($"TransferSearch/BookingDetail?BookingNumber={Id}");
        return data.Data;
    }

    public async Task<TransferPriceRange> Price(TransferPriceSearchModel model)
    {
        var data = await _client.PostAsync<ResponseModel<TransferPriceRange>>($"TransferSearch/Price", model);
        return data.Data;
    }
}
