namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelPaymentConfigDto
    {
        public Guid Id { get; set; }
        public Guid HotelDetailsId { get; set; }
        public string SenangPayMerchantId { get; set; }
    }
}
