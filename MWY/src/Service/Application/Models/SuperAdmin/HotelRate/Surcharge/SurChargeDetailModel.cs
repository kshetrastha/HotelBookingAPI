using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.HotelRate.Surcharge
{
    public class SurChargeDetailModel : SurChargeCreateModel
    {
        public Guid Id { get; set; }
        public Guid HotelRoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        public string SurChargeTypeName { get; set; }
        public List<HotelDropdownModel> RoomTypeList { get; set; } = new List<HotelDropdownModel>();    
        public List<HotelDropdownModel> SurchargeTypeList { get; set; } = new List<HotelDropdownModel>();   
    }
}
