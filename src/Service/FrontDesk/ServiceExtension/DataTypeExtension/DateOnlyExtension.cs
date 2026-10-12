
using System.Globalization;

namespace FrontDesk.ServiceExtension.DataTypeExtension;

public static class DateOnlyExtension
{
    public static string DayMonthFormat(this DateOnly value)
    {
        return value.ToString("ddd, dd MMM yyyy");
    }

    public static string YearMonthFormat(this DateOnly value)
    {
        return DateTime.ParseExact(value.ToString(), "M/d/yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd");
    }
}
