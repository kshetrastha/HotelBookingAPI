using System.Globalization;

namespace HotelBooking_Client.ServiceExtension.DataTypeExtension
{
    public static class DateTimeExtension
    {
        public static string DDMMYYYYFormat(this DateTime value)
        {
            return value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }        
        
        public static string MMDDYYYYFormat(this DateTime value)
        {
            return value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
        }

        public static string MMMddYYYYFormat(this DateTime value)
        {
            return value.ToString("MMM dd yyyy", CultureInfo.InvariantCulture);
        }
    }
}
