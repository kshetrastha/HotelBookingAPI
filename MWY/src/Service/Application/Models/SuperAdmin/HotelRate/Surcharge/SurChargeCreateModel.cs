using Application.Enum;
using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.Surcharge
{
    public class SurChargeCreateModel
    {
        public string Name { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public Guid SurChargeTypeId { get; set; }
        public double? Amount { get; set; }
        public bool IsAmountPercentage { get; set; }
        public Guid RatePlanId { get; set; }
        public List<Guid> HotelRoomTypeIds { get; set; }
        public bool IsChild { get; set; }
        public ChargeFor ChargeFor { get; set; }
        public List<HotelDropdownModel> RoomTypeList { get; set; } = new List<HotelDropdownModel>();    
        public List<HotelDropdownModel> SurchargeTypeList { get; set; } = new List<HotelDropdownModel>();   
    }
}
