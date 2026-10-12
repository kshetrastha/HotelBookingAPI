using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Features.Users.Queries.GetPaginatedUser;
using hotelBooking.Application.Features.Users.Queries.GetUserDetailById;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;

namespace hotelBooking.Application.Contracts.Persistence.UserDetails
{
    public interface IUserDetailsRepository
    {
        void Create(UserDetail basicDetail);
        void Update(UserDetail basicDetail);
        Task<List<UserDetail>> GetAllAsync();
        Task<UserDetail> GetUserDetailByIdAsync(Guid userid);
        Task<UserDetailsModel> GetUserDetail(GetDetailByIdQuery request);
        Task<UserDetailsPaginationDtos> GetAllUserPaginatedAsync(PaginationSetting setting, GetUserDetailsPaginatedQuery param);
    }
}
