using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Roles;
using hotelBooking.Application.Features.Master.Queries.GetMasterAmenitiesList.Dto;
using hotelBooking.Application.Features.Roles.Queries.RoleList.Model;
using hotelBooking.Domain.Entities.Roles.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Roles.Queries.RoleList
{
    public class RoleListQueryHandler : IRequestHandler<RoleListQuery, ResponseModel<RolePaginationDto>>
    {
        private readonly IRoleRepository _roleRepository;

        public RoleListQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<ResponseModel<RolePaginationDto>> Handle(RoleListQuery request, CancellationToken cancellationToken)
        {
            var data = await _roleRepository.GetListAsync(request);
            return new ResponseModel<RolePaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
    }
}
