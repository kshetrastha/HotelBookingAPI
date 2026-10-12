using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetBeddingTypeList.Dto
{
    public class BeddingTypePaginationDto : PaginationModel
    {
        public BeddingTypePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            TypeList = new List<BeddingTypeDto>();
        }
        public List<BeddingTypeDto> TypeList { get; set; } 
    }
}
