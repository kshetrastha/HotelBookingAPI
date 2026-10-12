using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Queries.RoleDetail
{
    public class RoleDetailQueryHandler : IRequestHandler<RoleDetailQuery, ResponseModel<RoleListDto>>
    {
        private readonly IRoleRepository _roleRepository;

        public RoleDetailQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<ResponseModel<RoleListDto>> Handle(RoleDetailQuery request, CancellationToken cancellationToken)
        {
            var data = await _roleRepository.GetByIdAsync(request.RoleId);
            return new ResponseModel<RoleListDto>
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
