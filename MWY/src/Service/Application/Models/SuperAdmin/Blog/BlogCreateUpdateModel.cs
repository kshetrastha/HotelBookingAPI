using Application.Enum;
using Application.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.Blog
{
    public class BlogCreateUpdateModel
    {
        public Guid Id { get; set; }
        public BlogEnum Category { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
        public string? Content { get; set; }
        public List<Guid>? Images { get; set; }
        public IFormFile? FormImages { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? FileUrl { get; set; }
        public string? OriginalName { get; set; }
        public List<BlogImageSearchDto> ImageList { get; set; }
    }

    public class BlogImageSearchDto : ImageSearchModel
    {
        public Guid FileMappingId { get; set; }
    }
}
