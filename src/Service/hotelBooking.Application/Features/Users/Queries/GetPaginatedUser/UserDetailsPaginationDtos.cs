using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;

namespace hotelBooking.Application.Features.Users.Queries.GetPaginatedUser
{
    public class UserDetailsPaginationDtos : PaginationModel
    {
        public UserDetailsPaginationDtos(PaginationSetting setting)
        {
            DataList = new List<UserDetailsDtos>();
            PaginationSetting =setting;
        }
        public List<UserDetailsDtos> DataList { get; set; }
    }
}
