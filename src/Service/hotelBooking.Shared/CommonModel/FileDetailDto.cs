namespace hotelBooking.Shared.CommonModel
{
    public class FileDetailDto
    {
        public Guid Id { get; set; }
        public string FileURL { get; set; }
        public string OriginalName { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public Guid TargetId { get; set; }
    }
}
