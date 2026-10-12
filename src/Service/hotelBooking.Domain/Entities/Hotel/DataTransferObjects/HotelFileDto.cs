namespace hotelBooking.Domain.Entities.Hotel.DataTransferObjects
{
    public class HotelFileDto
    {
        public Guid Id { get; set; }
        public string FileURL { get; set; }
        public string OriginalName { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public Guid HotelDetailsId { get; set; }
        public Guid PhotoCategoryId { get; set; }
    }
}
