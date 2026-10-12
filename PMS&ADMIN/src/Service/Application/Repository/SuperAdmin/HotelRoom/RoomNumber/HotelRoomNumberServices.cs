using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.RoomNumber;

namespace Application.Repository.SuperAdmin.HotelRoom.RoomNumber;

public class HotelRoomNumberServices : IHotelRoomNumberServices
{
    private readonly IClientService _client;

    public HotelRoomNumberServices(IClientService client)
    {
        _client = client;
    }

    public async Task<List<HotelRoomNumberDto>> GetList(Guid RoomTypeId)
    {
        List<HotelRoomNumberDto> model = new();
        var data = await _client.GetAsync<ResponseModel<List<HotelRoomNumberDto>>>($"Hotel/HotelRoomType/RoomNumber?HotelRoomTypeId={RoomTypeId}");
        if (data.Succeeded)
        {
            model = data.Data;
        }
        return model;
    }

    public async Task<ResponseModel<string>> Update(List<HotelRoomNumberDto> model, Guid RoomTypeId)
    {
        var data = await _client.PostAsync<ResponseModel<string>>("Hotel/HotelRoomType/UpdateRoomNumber", new
        {
            HotelRoomTypeId = RoomTypeId,
            DataList = model
        });
        return data;
    }
}
