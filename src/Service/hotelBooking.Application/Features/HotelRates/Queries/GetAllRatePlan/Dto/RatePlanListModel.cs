namespace hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan.Dto
{
    public record RatePlanListModel(Guid Id,string Name, string Code, DateOnly StartDate, DateOnly EndDate);
}
