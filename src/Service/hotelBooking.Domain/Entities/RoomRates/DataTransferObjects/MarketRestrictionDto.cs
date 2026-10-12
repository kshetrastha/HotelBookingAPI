namespace hotelBooking.Domain.Entities.RoomRates.DataTransferObjects
{
    public class MarketRestrictionDto
    {
        public Guid Id { get; set; }
        public bool IsSelected { get; set; }
        public decimal Surcharge { get; set; }
        public bool IsSurchargePercentage { get; set; }
        public Guid GroupNameId { get; set; }
        public Guid RatePlanId { get; set; }
        public string Name { get; set; }
    }
}
