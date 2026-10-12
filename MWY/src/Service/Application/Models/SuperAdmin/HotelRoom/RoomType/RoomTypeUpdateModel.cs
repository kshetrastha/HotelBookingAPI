using Application.Models.Common;

namespace Application.Models.SuperAdmin.HotelRoom.RoomType
{
    public class RoomTypeUpdateModel : RoomTypeCreateModel
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
