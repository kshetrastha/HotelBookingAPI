using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.Hotel.HotelFacilities
{
    public class HotelFacilitiesModal : HotelNameModel
    {
        public HotelFacilitiesModal()
        {
            Facilities = new();
        }
        public HotelFacilitiesCreateListModel Facilities { get; set; }
    }
}
