using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.EBankList.Dto
{
    public class EBankPaginationDto : PaginationModel
    {
        public EBankPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<EBankCodeDto>();
        }
        public List<EBankCodeDto> DataList { get; set; }
    }
}
