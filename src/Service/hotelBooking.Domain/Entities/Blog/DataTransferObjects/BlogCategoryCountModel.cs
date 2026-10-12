using hotelBooking.Shared.Enumerations.BlogEnumeration;

namespace hotelBooking.Domain.Entities.Blog.DataTransferObjects
{
    public class BlogCategoryCountModel
    {
        public BlogEnum Category { get; set; }
        public int Count { get; set; }
    }
}
