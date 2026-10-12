using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.Hotel.HotelAmenities
{
    public class HotelAmenitiesModal : HotelNameModel
    {
        public HotelAmenitiesModal()
        {
            Amenities = new();
        }
        public HotelAmenitiesCreateListModel Amenities { get; set; }
    }
}
