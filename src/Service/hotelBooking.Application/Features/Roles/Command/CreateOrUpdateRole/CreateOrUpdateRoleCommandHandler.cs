using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.CreateOrUpdateRole
{
    public class CreateOrUpdateRoleCommandHandler : IRequestHandler<CreateOrUpdateRoleCommand, ResponseModel<string>>
    {
        private readonly IRoleRepository _repository;

        public CreateOrUpdateRoleCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(CreateOrUpdateRoleCommand request, CancellationToken cancellationToken)
        {
            return await _repository.CreateOrUpdateAsync(request);
        }
    }
}
