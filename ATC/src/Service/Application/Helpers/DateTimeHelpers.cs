using System.Globalization;

namespace Application.Helpers
{
    public static class DateTimeHelpers
    {
        public static string DateOnlyFormat(this DateTime dateTimeValue)
        {
            return dateTimeValue.ToString("dd/M/yyyy", CultureInfo.InvariantCulture); ;
        }

        public static string DateOnlyMonthFirstFormat(this DateTime dateTimeValue)
        {
            return dateTimeValue.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture); ;
        }
        public static string DDMMYYYYFormat(this DateTime value)
        {
            return value.ToString("dd/MM/yyyy");
        }
        public static string DDMMYYYYFormat(this DateTime? value)
        {
            return value != null ? value.Value.ToString("dd/MM/yyyy") : "-";
        }
    }
}
