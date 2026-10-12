using HotelBooking_Client.Enum;
using HotelBooking_Client.Models.Hotel;

namespace HotelBooking_Client.Models.Blog
{
    public class BlogDetailViewModel : BlogListViewModel
    {
        public BlogEnum Category { get; set; }
        public List<BlogImageSearchDto> ImageList { get; set; }
    }
    public class BlogImageSearchDto : ImageSearchModel
    {
        public Guid FileMappingId { get; set; }
    }
}
