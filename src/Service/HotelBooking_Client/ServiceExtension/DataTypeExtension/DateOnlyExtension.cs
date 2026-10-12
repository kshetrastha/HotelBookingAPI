namespace HotelBooking_Client.ServiceExtension.DataTypeExtension
{
    public static class DateOnlyExtension
    {
        public static string DayMonthFormat(this DateOnly value)
        {
            return value.ToString("ddd, dd MMM yyyy");
        }

        public static string DDMMYYYYFormat(this DateOnly value)
        {
            return value.ToString("dd/MM/yyyy");
        }
        
        public static string DDMMYYYYFormat(this DateOnly? value)
        {
            return value.HasValue? value.Value.ToString("dd/MM/yyyy") : "-";
        }
    }
}
