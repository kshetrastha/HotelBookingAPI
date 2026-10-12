namespace Application.Models.SuperAdmin.HotelRate.RatePlan
{
    public class RatePlanUpdateModel
    {
        public Guid Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string SelectedDays { get; set; }
        public List<RateUpdateModel> RateList { get; set; }
    }

    public class RateUpdateModel
    {
        public Guid Id { get; set; }
        public Guid BeddingRoomTypeMatrixId { get; set; }
        public decimal Amount { get; set; }
        public decimal? Markup { get; set; }
        public bool IsMarkupPercentage { get; set; }
    }
}
