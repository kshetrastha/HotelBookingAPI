using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto
{
    public class BlogPaginationModel : PaginationModel
    {
        public BlogPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<BlogDetailDto>();
        }
        public List<BlogDetailDto> DataList { get; set; }
    }

    public class BlogDetailDto
    {
        public Guid Id { get; set; }
        public int TotalView { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FileUrl { get; set; }
        public string? OriginalName { get; set; }
    }
}
