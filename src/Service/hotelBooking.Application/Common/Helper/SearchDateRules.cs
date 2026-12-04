namespace hotelBooking.Application.Common.Helper
{
    /// <summary>Stay dates allowed for hotel search and availability: check-in from today up to N days ahead (default 365).</summary>
    public static class SearchDateRules
    {
        public static string? Validate(DateOnly checkIn, DateOnly checkOut, int maxDaysAhead)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var latest = today.AddDays(Math.Max(1, maxDaysAhead));
            if (checkIn < today)
                return "Check-in date cannot be in the past.";
            if (checkOut <= checkIn)
                return "Check-out date must be after the check-in date.";
            if (checkIn > latest)
                return $"Check-in date must be within {Math.Max(1, maxDaysAhead)} days from today (on or before {latest:dd MMM yyyy}).";
            if (checkOut > latest.AddDays(30))
                return "Stays can end at most 30 days after the latest allowed check-in date.";
            return null;
        }
    }
}
