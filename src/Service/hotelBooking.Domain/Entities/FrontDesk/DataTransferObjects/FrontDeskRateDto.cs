namespace hotelBooking.Domain.Entities.FrontDesk.DataTransferObjects;
public class FrontDeskRateDto
{
    public Guid RateId { get; set; }
    public Guid AllotmentId { get; set; }
    public Guid RatePlanId { get; set; }
    public Guid HotelDetailsId { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public decimal AdultSurcharge { get; set; }
    public decimal ChildSurcharge { get; set; }
}
