namespace Application.Helpers
{
    public static class DateOnlyHelper
    {
        public static string DDMMYYYYFormat(this DateOnly value)
        {
            return value.ToString("dd/MM/yyyy");
        }

        public static string DDMMYYYYFormat(this DateOnly? value)
        {
            return value.HasValue ? value.Value.ToString("dd/MM/yyyy") : "-";
        }
    }
}
