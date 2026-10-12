namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelFacilitiesDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsProvided { get; set; }
        public bool IsPaid { get; set; }
        public double? Price { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid FacilitiesId { get; set; }
    }
}
