using HotelBooking_Client.Interface;
using HotelBooking_Client.Models.Common;
using HotelBooking_Client.Models.Cregis;
using HotelBooking_Client.Models.Hotel;
using HotelBooking_Client.Models.Payment.Common;
using HotelBooking_Client.Models.Payment.SenangPayModels;
using HotelBooking_Client.Models.PrologueAPI;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;

namespace HotelBooking_Client.Repository;

public class HotelService : IHotelService
{
    private readonly IClientService _clientService;
    private readonly IUtilitiesService _utilitiesService;

    public HotelService(IClientService clientService, IUtilitiesService utilitiesService)
    {
        _clientService = clientService;
        _utilitiesService = utilitiesService;
    }

    public async Task<HotelSearchModel> GetData(HotelSearchModel model)
    {
        var data = await _clientService.PostAsync<ResponseModel<HotelSearchModel>>($"HotelSearch/Search", model);
        if (!data.Succeeded)
        {
            model.SearchMessage = data.Message;
            model.DataList = data.Data?.DataList ?? new();
            model.TravelPrologueExhausted = model.ChariotExhausted = model.ATCExhausted = true;
            return model;
        }
        model.TotalRow = data.Data.TotalRow;
        model.DataList = data.Data.DataList;
        model.Room = model.PAX.Count;
        model.PAX = model.PAX;
        model.Adult = model.PAX.Sum(x => x.Adult);
        model.Child = model.PAX.Sum(x => x.Child);
        model.ExternalSurcharges = data.Data.ExternalSurcharges;

        model.ATCExhausted = data.Data.ATCExhausted;
        model.ChariotExhausted = data.Data.ChariotExhausted;
        model.TravelPrologueExhausted = data.Data.TravelPrologueExhausted;
        model.ATCCount = data.Data.ATCCount;
        model.ChariotCount = data.Data.ChariotCount;
        model.TravelAffiliateCount = data.Data.TravelAffiliateCount;
        model.RequestId = data.Data.RequestId;
        return model;
    }

    public async Task AddHistory(object model)
    {
        await _clientService.PostAsync<ResponseModel<string>>($"HotelSearch/CreateSearchHistory", model);
    }

    public async Task<HotelDetailSearchDto> GetDetail(HotelDetailSearchModel model)
    {
        try
        {
            if (model.PAX is null || !model.PAX.Any())
            {
                model.PAX.Add(new SearchPAXModel()
                {
                    RoomNumber = 1,
                    Adult = model.Adult,
                    Child = model.Child
                });
            }

            //var response = await _clientService.PostAsync<ResponseModel<HotelDetailSearchDto>>($"HotelSearch/Detail", model);

            var data = (await _clientService.PostAsync<ResponseModel<HotelDetailSearchDto>>($"HotelSearch/Detail", model)).Data;
            if (data == null)
            {
                var ex = new Exception("No Rooms Found");
                ex.Data["Input"] = "Try again later";
                throw ex;
            }
            data.DateRange = model.DateRange;
            data.Room = model.Room;
            data.PAX = model.PAX;
            data.Adult = model.PAX.Sum(x => x.Adult);
            data.Child = model.PAX.Sum(x => x.Child);
            return data;
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public async Task<RoomDetailSearchModel> GetDetail(Guid BeddingRoomTypeMatrixId)
    {
        var data = (await _clientService.GetAsync<ResponseModel<RoomDetailSearchModel>>($"HotelSearch/RoomDetail?BeddingRoomTypeMatrixId={BeddingRoomTypeMatrixId}")).Data;
        return data;
    }

    public async Task<HotelCheckoutModel> RoomConfirmation(HotelCheckoutModel model)
    {
        var data = (await _clientService.PostAsync<ResponseModel<HotelCheckoutModel>>($"HotelSearch/RoomConfirmation", model)).Data;
        return data;
    }

    public async Task<ResponseModel<string>> CreateBooking(HotelCheckoutModel model)
    {
        var data = await _clientService.PostAsync<ResponseModel<string>>($"HotelSearch/CreateBooking", model);
        return data;
    }

    public async Task<ResponseModel<string>> CompleteBooking(SenangPayResponseModel model)
    {
        var data = await _clientService.PostAsync<ResponseModel<ResponseModel<string>>>($"HotelSearch/CompleteBooking", model);
        return data.Data;
    }

    public async Task<ResponseModel<string>> CompleteFreeBooking(string BookingNumber)
    {
        var data = await _clientService.PostAsync<ResponseModel<ResponseModel<string>>>($"HotelSearch/CompleteFreeBooking", new { BookingNumber });
        return data.Data;
    }

    public async Task<BookingDetailModel> BookingDetail(string Id)
    {
        if(Id.StartsWith("TP-"))
        {
            var data = await _clientService.GetAsync<ResponseModel<BookingDetailModel>>($"HotelSearch/BookingDetailForTp?BookingId={Id}");
            data.Data.AllowCancel = true;
            return data.Data;
        }
        else
        {
            var data = await _clientService.GetAsync<ResponseModel<BookingDetailModel>>($"HotelSearch/BookingDetail?BookingId={Id}");
            return data.Data;

        }
          
    }

    public async Task<ResponseModel<CreateSenangPayModel>> GetPaymentURL(string BookingNumber)
    {
        var data = await _clientService.GetAsync<ResponseModel<CreateSenangPayModel>>($"HotelSearch/PaymentUrl?BookingNumber={BookingNumber}");
        return data;
    }

    public async Task<ResponseModel<string>> GetPaymentStatus(string bookingNumber)
    {
        var data = await _clientService.GetAsync<ResponseModel<string>>($"HotelSearch/CheckStatus?BookingOrderId={bookingNumber}");
        return data;
    }
    public async Task<ResponseModel<CreateSenangPayModel>> GetPaymentURLForTP(string BookingNumber)
    {
        var data = await _clientService.GetAsync<ResponseModel<CreateSenangPayModel>>($"HotelSearch/SenangPayUrlForTp?BookingOrderId={BookingNumber}");
        return data;
    }
    public async Task<ResponseModel<CheckOutHotelModel>> GetRoomRates(CheckOutHotelModel model)
    {
        var data = await _clientService.PostAsync<ResponseModel<CheckOutHotelModel>>($"TravelPrologue/GetRoomRates", model);
        data.Data.Currency = model.Currency;
        return data;
    }

    public async Task<ResponseModel<BookOrderModel>> BookTravelPrologueRooms(CheckOutHotelModel model)
    {
        var data = await _clientService.PostAsync<ResponseModel<BookOrderModel>>($"TravelPrologue/BookHotel", model);
        return data;
    }
    public async Task<ResponseModel<CregisAddressResponse>> GetCregisAddress(CregisAddressRequest req)
    {
        var data = await _clientService.PostAsync<ResponseModel<CregisAddressResponse>>($"Cregis/GenerateAddress", req);
        return data;
    }
    public async Task<ResponseModel<string>> CancelBooking(CancelBooking model)
    {
        var data = await _clientService.PostAsync<ResponseModel<string>>($"TravelPrologue/Cancel", model);
        return data;
    }
}

