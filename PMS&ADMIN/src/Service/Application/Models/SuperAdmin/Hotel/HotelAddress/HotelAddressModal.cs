using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.Hotel.HotelAddress
{
    public class HotelAddressModal : HotelNameModel
    {
        public HotelAddressModal()
        {
            Address = new();
        }

        public HotelAddressCreateModel Address { get; set; }
    }
}
