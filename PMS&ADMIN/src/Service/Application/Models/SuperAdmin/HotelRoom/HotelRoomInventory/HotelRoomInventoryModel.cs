using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomInventory
{
    public class HotelRoomInventoryModel : HotelNameModel
    {
        public List<InventoryDto> DataList { get; set; }
    }
}
