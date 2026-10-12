namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RatesDetailSearchModel
    {
        public Guid RatePlanId { get; set; }
        public Guid RoomTypeId { get; set; }
        public DateOnly StartDate
        {
            get
            {
                return DateOnly.FromDateTime(Start);
            }
        }
        public DateOnly EndDate
        {
            get
            {
                return DateOnly.FromDateTime(End);
            }
        }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
