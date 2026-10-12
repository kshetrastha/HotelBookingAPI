using FluentValidation;
using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.UpdateRolePermissions
{
    public class UpdateRolePermissionsCommand : IRequest<ResponseModel<string>>
    {
        public string RoleId { get; set; } = default!;
        public List<string> Permissions { get; set; } = default!;
    }
    public class UpdateRolePermissionsRequestValidator : AbstractValidator<UpdateRolePermissionsCommand>
    {
        public UpdateRolePermissionsRequestValidator()
        {
            RuleFor(r => r.RoleId)
                .NotEmpty();
            RuleFor(r => r.Permissions)
                .NotNull();
        }
    }
}
