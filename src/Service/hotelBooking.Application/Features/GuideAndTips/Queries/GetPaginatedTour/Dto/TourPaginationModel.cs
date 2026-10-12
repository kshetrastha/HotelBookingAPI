using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto
{
    public class TourPaginationModel : PaginationModel
    {
        public TourPaginationModel(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<TourPaginationDto>();
        }
        public List<TourPaginationDto> DataList { get; set; }
    }

    public class TourPaginationDto
    {
        public Guid Id { get; set; }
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
