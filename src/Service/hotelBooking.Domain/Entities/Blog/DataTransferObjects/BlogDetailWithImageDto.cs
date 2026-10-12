using hotelBooking.Domain.Entities.Client.DataTransferObjects;
using hotelBooking.Shared.Enumerations.BlogEnumeration;

namespace hotelBooking.Domain.Entities.Blog.DataTransferObjects
{
    public class BlogDetailWithImageDto
    {
        public Guid Id { get; set; }
        public BlogEnum Category { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public List<BlogImageSearchDto> ImageList { get; set; }
    }
    public class BlogImageSearchDto : ImageSearchDto
    {
        public Guid FileMappingId { get; set; }
    }
}
