using FrontDesk.Interface.Booking;
using FrontDesk.Interface.Common;
using FrontDesk.Models.Booking;
using FrontDesk.Models.Common;
using System.Reflection;

namespace FrontDesk.Repository.Booking;

public class BookingService : IBookingService
{
    private readonly IClientService _client;

    public BookingService(IClientService client)
    {
        _client = client;
    }

    public async Task<HotelTransactionPaginationModel> GetAll(HotelTransactionPaginationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<HotelTransactionPaginationModel>>("Transactions/Hotel", model);
        if (data.Succeeded)
        {
            data.Data.HotelId = model.HotelId;
            return data.Data;
        }
        return model;
    }

    public async Task<ExendedBookingDetailModel> Detail(string Id)
    {
        var data = await _client.GetAsync<ResponseModel<ExendedBookingDetailModel>>($"FrontHotel/Detail?Id={Id}");
        return data.Data;
    }
}
