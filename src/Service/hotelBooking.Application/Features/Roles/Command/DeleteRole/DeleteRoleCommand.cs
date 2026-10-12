using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.DeleteRole
{
    public class DeleteRoleCommand : IRequest<ResponseModel<string>>
    {
        public string Id { get; set; }
    }
}
