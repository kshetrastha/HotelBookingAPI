using hotelBooking.Domain.Entities.Client.DataTransferObjects;

namespace hotelBooking.Domain.Entities.GuideAndTips.DataTransferObjects
{
    public class TourGuideDto
    {
        public Guid Id { get; set; }
        public Guid FileMappingId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<ImageSearchDto> ImageList { get; set; }
    }
}
