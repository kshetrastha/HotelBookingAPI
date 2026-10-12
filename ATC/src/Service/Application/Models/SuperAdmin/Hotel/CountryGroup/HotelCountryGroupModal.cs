using Application.Models.SuperAdmin.Hotel.Common;

namespace Application.Models.SuperAdmin.Hotel.CountryGroup
{
    public class HotelCountryGroupModal : HotelNameModel
    {
        public HotelCountryGroupModal() { GroupData = new(); }
        public CountryGroupPaginationModel GroupData { get; set; }
    }
}
