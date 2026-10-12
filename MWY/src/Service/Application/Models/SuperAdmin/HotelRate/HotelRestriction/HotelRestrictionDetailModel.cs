namespace Application.Models.SuperAdmin.HotelRate.HotelRestriction
{
    public class HotelRestrictionDetailModel: HotelRestrictionCreateModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
    }
}
