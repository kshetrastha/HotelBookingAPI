namespace hotelBooking.Domain.Entities.Client.DataTransferObjects
{
    public class ImageSearchDto
    {
        public string PhotoCategory { get; set; }
        public string FileURL { get; set; }
        public string OriginalName { get; set; }
        public string ContentType { get; set; }
    }
}
