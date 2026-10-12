using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;

namespace hotelBooking.Application.Features.Roles.Queries.RoleList.Model
{
    public class RolePaginationDto : PaginationModel
    {
        public RolePaginationDto(PaginationSetting setting)
        {
            PaginationSetting = setting;
            DataList = new List<RoleListDto>();
        }
        public List<RoleListDto> DataList { get; set; }
    }
}
