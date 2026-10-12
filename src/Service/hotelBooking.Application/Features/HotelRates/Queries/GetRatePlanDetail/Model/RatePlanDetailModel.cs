namespace hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail.Model
{

    public class RatePlanDetailModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Code { get; set; } = default!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
