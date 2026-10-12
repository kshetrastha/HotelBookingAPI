using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetPhotoCategoryList.Dto
{
    public class PhotoCategoryPaginationDto : PaginationModel
    {
        public PhotoCategoryPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            PhotoCategoryList = new List<PhotoCategoryDto>();
        }
        public List<PhotoCategoryDto> PhotoCategoryList { get; set; }
    }
}
