using System.Globalization;

namespace HotelBooking_Client.ServiceExtension.DataTypeExtension
{
    public static class IntegerExtension
    {
        public static string GetMonth(this int value)
        {
            var month = new DateTime(1, value, 1).ToString("MMM", CultureInfo.InvariantCulture).ToUpper();
            return month;
        }
    }
}
