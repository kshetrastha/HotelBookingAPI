using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Queries.RoleDetail
{
    public class RoleDetailQuery : IRequest<ResponseModel<RoleListDto>>
    {
        public string RoleId { get; set; }
    }
}
