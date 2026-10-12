using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities;

namespace Application.Repository.SuperAdmin.HotelRoom.HotelRoomFacilities
{
    public class HotelRoomFacilitiesRepository : IHotelRoomFacilitiesService
    {
        private readonly IClientService _client;

        public HotelRoomFacilitiesRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<string>> AddOrUpdate(HotelRoomFacilitiesCreateListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelRoomFacilities/Update", model);
            return data;
        }

        public async Task<List<HotelRoomFacilitiesDto>> Get(Guid hotelRoomTypeId)
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelRoomFacilitiesDto>>>($"Hotel/HotelRoomFacilities/GetList?RoomTypeId={hotelRoomTypeId}");
            return data.Data;
        }
    }
}
