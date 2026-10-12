namespace hotelBooking.Domain.Entities.RoomRates.DataTransferObjects
{
    public class ChargeablesDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal Markup { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
