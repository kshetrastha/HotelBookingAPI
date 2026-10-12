namespace hotelBooking.Application.Features.HotelRates.Queries.GetChargeableDetail.Model
{
    public class ChargeableDetailModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public decimal Markup { get; set; }
        public bool IsChargedUpfront { get; set; }
        public bool IsPerNightPerPax { get; set; }
        public bool IsChild { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid RatePlanId { get; set; }
    }
}
