namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class FacilitiesSearchDto
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public bool IsPaid { get; set; }
    }
}
