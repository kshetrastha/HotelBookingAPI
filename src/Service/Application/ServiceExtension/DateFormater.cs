namespace Application.ServiceExtension
{
    public static class DateFormater
    {
        public static string FormatDate(this DateOnly date)
        {
            return date.ToString("dd-MMM-yyyy");

        }

    }
}
