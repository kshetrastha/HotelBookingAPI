namespace hotelBooking.Domain.Common.Email
{
    public class AttachmentForEmail
    {
        public byte[] FileBytes { get; set; }
        public string FileType { get; set; }
        public string? FileName { get; set; }
    }
}
