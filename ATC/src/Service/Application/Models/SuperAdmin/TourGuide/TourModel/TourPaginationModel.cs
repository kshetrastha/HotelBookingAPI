using Application.Models.Common;

namespace Application.Models.SuperAdmin.TourGuide.TourModel
{
    public class TourPaginationModel
    {
        public PaginationModel PaginationSetting { get; set; } = new();
        public string? Keyword { get; set; }

        public List<TourDetailDto> DataList{ get; set; }
    }
}
