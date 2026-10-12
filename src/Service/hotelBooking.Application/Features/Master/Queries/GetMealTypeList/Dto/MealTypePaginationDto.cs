using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetMealTypeList.Dto
{
    public class MealTypePaginationDto : PaginationModel
    {
        public MealTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            MealList = new List<MealTypeDto>();
        }
        public List<MealTypeDto> MealList { get; set; }
    }
}
