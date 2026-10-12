using HotelBooking_Client.Models.Common;

namespace HotelBooking_Client.Models.Blog
{
    public class BlogPaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new();
        public string? Keyword { get; set; }
        public int? Category { get; set; }
        public List<BlogListViewModel> DataList { get; set; }
    }
}
