using MediatR;
using hotelBooking.Application.Common.Model;

namespace hotelBooking.Application.Features.Users.Queries.GetPaginatedUser
{
    public class GetUserDetailsPaginatedQuery : PaginationModel, IRequest<ResponseModel<UserDetailsPaginationDtos>>
    {
        public string? Keyword { get; set; }
    }
}
