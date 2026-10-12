using Application.Models.Common;

namespace Application.Models.SuperAdmin.Blog
{
    public class BlogPaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new();
        public string? Keyword { get; set; }

        public List<BlogDetailDto> DataList { get; set; }
    }
}
