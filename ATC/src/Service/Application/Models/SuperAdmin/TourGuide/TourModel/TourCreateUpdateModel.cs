using Application.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace Application.Models.SuperAdmin.TourGuide.TourModel
{
    public class TourCreateUpdateModel
    {
        public Guid Id { get; set; }
        public Guid FileMappingId { get; set; }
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
        public List<ImageSearchModel> ImageList { get; set; }
    }
}
