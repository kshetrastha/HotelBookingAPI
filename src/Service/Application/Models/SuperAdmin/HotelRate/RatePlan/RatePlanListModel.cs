namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RatePlanListModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
