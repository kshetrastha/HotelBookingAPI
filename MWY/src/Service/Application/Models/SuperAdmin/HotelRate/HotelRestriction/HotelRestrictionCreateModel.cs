using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.HotelRestriction
{
    public class HotelRestrictionCreateModel
    {
        public List<Guid> HotelRoomTypeIds { get; set; }
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public int DaysBeforeArrival { get; set; }
        public int DaysWithinArrival { get; set; }
        public int MinNight { get; set; }
        public int MinRoom { get; set; }
        public int MaxRoom { get; set; }
        public int MinAdult { get; set; }
        public int MinChild { get; set; }
        public Guid RatePlanId { get; set; }
        public List<HotelDropdownModel> RoomTypeList { get; set; } = new List<HotelDropdownModel>();

    }
}
