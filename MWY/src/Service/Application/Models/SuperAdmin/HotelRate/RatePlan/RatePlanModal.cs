namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RatePlanModal
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid HotelDetailsId { get; set; }
    }
}
