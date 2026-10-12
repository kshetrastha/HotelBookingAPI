namespace hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects
{
    public class HotelCommissionDto
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string HotelName { get; set; }
        public decimal CommissionPercentage { get; set; }
    }

    public class HotelCommissionCreateModel
    {
        public Guid HotelDetailsId { get; set; }
        public decimal CommissionPercentage { get; set; }
    }
}
