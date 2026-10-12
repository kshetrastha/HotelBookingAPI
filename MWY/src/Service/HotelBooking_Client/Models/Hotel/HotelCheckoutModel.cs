using HotelBooking_Client.Enum;
using System.Reflection;

namespace HotelBooking_Client.Models.Hotel
{
    public class HotelCheckoutModel : BasicHotelSearchModel
    {
        public List<SearchPAXModel> PAX { get; set; } = new();
        public List<PAXUserDetailModel> PAXDetail { get; set; } = new();

        public LoyaltyDropdown UseLoyaltyPoint { get; set; } = LoyaltyDropdown.None;
        public double LoyaltyPoint { get; set; }
        public ContactPersonDetailDto ContactPerson { get; set; } = new();
        public string Origin { get; set; } = default!;
        public List<SelectedHotelRoomDto> roomList { get; set; } = [];
        public List<SearchDetailDto> HotelList { get; set; } = [];
        public string PaymentType { get; set; }

        public double Amount(double userLoyalty)
        {
            double totalPrice = roomList.Sum(x => x.PriceSelected);
            if (UseLoyaltyPoint != LoyaltyDropdown.None)
            {
                if (UseLoyaltyPoint == LoyaltyDropdown.UseAll)
                    totalPrice -= userLoyalty;
                else
                    totalPrice -= LoyaltyPoint;

            }
            return totalPrice;
        }
    }

    public class PAXUserDetailModel
    {
        public int RoomNumber { get; set; }
        public string FullName { get; set; }
        public string Country { get; set; }
    }

}
