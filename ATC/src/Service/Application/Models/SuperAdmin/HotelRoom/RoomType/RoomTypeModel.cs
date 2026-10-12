using Application.Models.SuperAdmin.HotelRoom.HotelBedding;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomAmenities;
using Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities;

namespace Application.Models.SuperAdmin.HotelRoom.RoomType
{
    public class RoomTypeModel : RoomTypeDto
    {
        public List<HotelBeddingCreateModel>? BeddingList { get; set; }
        public List<HotelRoomFacilitiesCreateModel>? FacilitiesList { get; set; }
        public List<HotelRoomAmenitiesCreateModel>? AmenitiesList { get; set; }
    }

    public class RoomTypeDto
    {
        public Guid Id { get; set; }
        public string RoomTypeName { get; set; }
        public int? RoomNumber { get; set; }
        public int? AvailableRooms { get; set; }
        public bool IsProvided { get; set; }
        public string? Description { get; set; }
        public Guid RoomTypeId { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
