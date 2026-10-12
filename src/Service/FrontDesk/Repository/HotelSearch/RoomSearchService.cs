using FrontDesk.Interface.Common;
using FrontDesk.Interface.RoomSearch;
using FrontDesk.Models.Allotment;
using FrontDesk.Models.Booking;
using FrontDesk.Models.Common;
using FrontDesk.Models.HotelSearch;

namespace FrontDesk.Repository.HotelSearch;

public class RoomSearchService : IRoomSearchService
{
    private readonly IClientService _client;

    public RoomSearchService(IClientService client)
    {
        _client = client;
    }
    public async Task<List<HotelRoomTypeListModel>> GetList(Guid HotelId)
    {
        List<HotelRoomTypeListModel> model = new();
        var data = await _client.GetAsync<ResponseModel<List<HotelRoomTypeListModel>>>($"Hotel/HotelRoomType/GetList?HotelId={HotelId}");
        if (data.Succeeded)
        {
            model = data.Data;
        }
        return model;
    }

    public async Task<List<RoomWithAllotmentModel>> GetRooms(HotelSearchModel model)
    {
        var data = await _client.PostAsync<ResponseModel<List<RoomWithAllotmentModel>>>($"FrontHotel/RoomList", model);
        return data.Data;
    }

    public async Task<List<RoomWithAllotmentModel>> GetRooms(DateOnly CheckInDate, DateOnly CheckOutDate, string hotelId)
    {
        var data = await _client.GetAsync<ResponseModel<List<RoomWithAllotmentModel>>>($"FrontHotel/RoomList?HotelDetailsId={hotelId}" +
            $"&CheckInDate={CheckInDate}&CheckOutDate={CheckOutDate}");
        return data.Data;
    }

    public async Task<ResponseModel<List<HotelRateModel>>> PriceList(Guid BeddingRoomTypeMatrixId, DateOnly CheckInDate, DateOnly CheckOutDate, Guid RatePlanId)
    {
        var data = await _client.GetAsync<ResponseModel<List<HotelRateModel>>>($"FrontHotel/PriceList?BeddingRoomTypeMatrixId={BeddingRoomTypeMatrixId}" +
            $"&CheckInDate={CheckInDate}&CheckOutDate={CheckOutDate}&RatePlanId={RatePlanId}");
        return data;
    }

    public async Task<ResponseModel<string>> CreateBooking(HotelReservationModel model)
    {
        var data = await _client.PostAsync<ResponseModel<string>>($"FrontHotel/SelfBooking", model);
        return data;
    }

    public async Task<ReservationRoomListModel> ReservationRoom(string Id)
    {
        var data = await _client.GetAsync<ResponseModel<ReservationRoomListModel>>($"FrontHotel/ReservationRoomList?BookingNumber={Id}");
        return data.Data;
    }

    public async Task<List<RoomNumberList>> ReservationRoom(List<Guid> Ids)
    {
        var data = await _client.PostAsync<ResponseModel<List<RoomNumberList>>>($"FrontHotel/RoomNumber", new { RoomTypeId = Ids });// ?={string.Join(',', Ids)}");
        return data.Data;
    }

    public async Task UploadDocuments(List<DocumentListModel> DocumentList, string bookingNumber)
    {
        foreach (var docs in DocumentList)
        {
            docs.FrontDocumentFileId = await _client.SingleUpload(new SingleFileUploadModel() { File = docs.FrontFile, FileLocation = $"Booking/{bookingNumber}" });
            if (docs.BackFile != null)
                docs.BackDocumentFileId = await _client.SingleUpload(new SingleFileUploadModel() { File = docs.BackFile, FileLocation = $"Booking/{bookingNumber}" });
        }
    }

    public async Task<ResponseModel<string>> CreateReservation(ReservationRoomListModel model)
    {
        foreach (var room in model.RoomList)
        {
            foreach (var bookedRoom in room.BookedRoomDetail)
            {
                foreach (var user in bookedRoom.UserList)
                {
                    if (user.DocumentList != null && user.DocumentList.Any(x => x.FrontFile != null))
                        await UploadDocuments(user.DocumentList, model.BookingNumber);
                }
            }
        }
        var data = await _client.PostAsync<ResponseModel<string>>($"FrontHotel/ReservationDetail", model);
        return data;
    }
}
