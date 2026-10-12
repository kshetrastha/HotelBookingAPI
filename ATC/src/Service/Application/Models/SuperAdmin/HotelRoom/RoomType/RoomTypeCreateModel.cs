using Application.Models.Common;

namespace Application.Models.SuperAdmin.HotelRoom.RoomType
{
    public class RoomTypeCreateModel
    {
        public Guid RoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public string? Description { get; set; }
        public List<Select2DropdownModel>? RoomTypeList { get; set; }
    }
}
