using FluentValidation;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.CreateOrUpdateRole
{
    public class CreateOrUpdateRoleCommand : IRequest<ResponseModel<string>>
    {
        public string? Id { get; set; }
        public string Name { get; set; } = default!;
        public bool IsShowAdminSidebar { get; set; }
        public bool IsHotelUser { get; set; }
        public bool IsFrontDesk { get; set; }
        public string? Description { get; set; }
    }

    public class CreateOrUpdateRoleRequestValidator : AbstractValidator<CreateOrUpdateRoleCommand>
    {
        public CreateOrUpdateRoleRequestValidator(IRoleRepository roleService) =>
            RuleFor(r => r.Name)
                .NotEmpty()
                .MustAsync(async (role, name, _) => !await roleService.ExistsAsync(name, role.Id))
                    .WithMessage("Similar Role already exists.");
    }
}
