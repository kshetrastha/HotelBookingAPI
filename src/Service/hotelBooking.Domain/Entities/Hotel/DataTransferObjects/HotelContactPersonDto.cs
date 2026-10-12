namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelContactPersonDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid ContactType { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Guid HotelDetailsId { get; set; }
    }

    public class HotelContactPersonDetail : HotelContactPersonDto
    {
        public bool IsActive { get; set; }
    }
}
