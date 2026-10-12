namespace Application.Models.SuperAdmin.HotelRoom.HotelRoomFacilities
{
    public class HotelRoomFacilitiesCreateModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public Guid RoomFacilitiesId { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
    }

    public class HotelRoomFacilitiesCreateListModel
    {
        public List<HotelRoomFacilitiesCreateModel> FacilitiesList { get; set; }
    }
}
