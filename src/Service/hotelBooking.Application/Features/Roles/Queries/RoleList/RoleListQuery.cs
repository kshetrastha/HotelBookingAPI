using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Roles.Queries.RoleList.Model;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Queries.RoleList
{
    public class RoleListQuery : PaginationModel, IRequest<ResponseModel<RolePaginationDto>>
    {
        public string? Keyword { get; set; }
    }
}
