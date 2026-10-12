using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.UpdateRolePermissions
{
    public class UpdateRolePermissionsCommandHandler : IRequestHandler<UpdateRolePermissionsCommand, ResponseModel<string>>
    {
        private readonly IRoleRepository _repository;

        public UpdateRolePermissionsCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            return await _repository.UpdatePermissionsAsync(request, cancellationToken);
        }
    }
}
