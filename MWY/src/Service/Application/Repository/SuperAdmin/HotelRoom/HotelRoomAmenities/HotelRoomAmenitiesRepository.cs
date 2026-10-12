using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;

namespace Application.Repository.SuperAdmin.HotelRoom.HotelRoomAmenities
{
    public class HotelRoomAmenitiesRepository : IHotelRoomAmenitiesService
    {
        private readonly IClientService _client;

        public HotelRoomAmenitiesRepository(IClientService client)
        {
            _client = client;
        }

        public async Task<ResponseModel<string>> AddOrUpdate(HotelRoomAmenitiesCreateListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelRoomAmenities/Update", model);
            return data;
        }

        public async Task<List<HotelRoomAmenitiesDto>> Get(Guid hotelRoomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelRoomAmenitiesDto>>>($"Hotel/HotelRoomAmenities/GetList?RoomTypeId={hotelRoomTypeId}");
            return data.Data;
        }
    }
}
