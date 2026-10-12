using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;

namespace hotelBooking.Application.Features.Master.Queries.GetCancellationPolicyList.Dto
{
    public class CancellationPolicyPaginationDto : PaginationModel
    {
        public CancellationPolicyPaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            PolicyList = new List<CancellationPolicyDto>();
        }
        public List<CancellationPolicyDto> PolicyList { get; set; }

    }
}
