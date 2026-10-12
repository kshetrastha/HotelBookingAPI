namespace HotelBooking_Client.Models.Common
{
    public class FileDetailModel
    {
        public Guid Id { get; set; } = Guid.Empty;
        public string FileURL { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public Guid TargetId { get; set; } = Guid.Empty;
    }
}
