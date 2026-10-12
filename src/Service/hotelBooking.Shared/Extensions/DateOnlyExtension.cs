using System.Globalization;

namespace hotelBooking.Shared.Extensions
{
    public static class DateOnlyExtension
    {
        /// <summary>
        /// Return datetime as string in dd/M/yyyy format
        /// </summary>
        /// <param name="dateTimeValue"></param>
        /// <returns></returns>
        public static string DayMonthFormat(this DateOnly dateTimeValue)
        {
            return dateTimeValue.ToString("dddd, dd MMMM yyyy", CultureInfo.InvariantCulture); ;
        }
    }
}
