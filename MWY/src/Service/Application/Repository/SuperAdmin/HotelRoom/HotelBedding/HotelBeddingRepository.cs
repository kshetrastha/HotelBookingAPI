using Application.Interface;
using Application.Interface.SuperAdmin.HotelRoom;
using Application.Models.Common;
using Application.Models.SuperAdmin.HotelRoom.HotelBedding;

namespace Application.Repository.SuperAdmin.HotelRoom.HotelBedding
{
    public class HotelBeddingRepository : IHotelBeddingService
    {
        private readonly IClientService _client;

        public HotelBeddingRepository(IClientService client)
        {
            _client = client;
        }
        public async Task<ResponseModel<string>> AddOrUpdate(HotelBeddingCreateListModel model)
        {
            var data = await _client.PutAsync<ResponseModel<string>>($"Hotel/HotelBeddingType/Update", model);
            return data;
        }

        public async Task<List<HotelBeddingDetail>> Get(Guid hotelRoomTypeId,Guid hotelId   )
        {
            var data = await _client.GetAsync<ResponseModel<List<HotelBeddingDetail>>>($"Hotel/HotelBeddingType/GetList?HotelRoomTypeId={hotelRoomTypeId}&HotelId={hotelId}");
            return data.Data;
        }
    }
}
