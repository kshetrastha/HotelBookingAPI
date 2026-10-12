namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class PopularLandmarkDto
    {
        public Guid Id { get; set; }
        public Guid HotelDetailId { get; set; }
        public int Type { get; set; }
        public string Name { get; set; }
        public double Distance { get; set; } //---> always in KM

    }
}
