namespace Application.Models.SuperAdmin.HotelRate.HotelRestriction
{
    public class UpdateRestrictionListModel: HotelRestrictionCreateModel
    {
        public List<Guid> Ids { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
    }
}
