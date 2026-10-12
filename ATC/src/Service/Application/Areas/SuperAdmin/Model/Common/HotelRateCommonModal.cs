using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Areas.SuperAdmin.Model.Common
{
    public class HotelRateCommonModal
    {
        public Guid Id { get; set; }
        public string? Name { get; set; } = null!;
        public Guid RatePlanId { get; set; }
        public List<HotelDropdownModel> RoomTypeList { get; set; } = new();
    }
}
