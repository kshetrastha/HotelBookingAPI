using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Command.DeleteRole
{
    public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, ResponseModel<string>>
    {
        private readonly IRoleRepository _repository;

        public DeleteRoleCommandHandler(IRoleRepository repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteAsync(request.Id);
            throw new NotImplementedException();
        }
    }
}
