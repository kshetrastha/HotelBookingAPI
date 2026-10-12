using System.ComponentModel;

namespace HotelBooking_Client.Enum
{
    enum SideBarEnum
    {
        [Description("Dashboard")]
        Dashboard =1,
        [Description("Booking History")]
        BookingHistory,
        [Description("Loyalty")]
        Loyalty,
        [Description("Setting")]
        Setting
    }
}
