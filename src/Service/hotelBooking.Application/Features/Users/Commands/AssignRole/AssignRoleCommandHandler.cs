using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.AssignRole
{
    public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, ResponseModel<string>>
    {
        private readonly IUserService _repository;

        public AssignRoleCommandHandler(IUserService repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(AssignRoleCommand request, CancellationToken cancellationToken)
        {
            return await _repository.AssignRolesAsync(request);
        }
    }
}
