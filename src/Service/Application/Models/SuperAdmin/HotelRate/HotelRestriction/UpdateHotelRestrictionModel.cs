namespace Application.Models.SuperAdmin.HotelRate.HotelRestriction
{
    public class UpdateHotelRestrictionModel : HotelRestrictionCreateModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
    }
}
