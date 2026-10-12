using AutoMapper;
using MediatR;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.ResponseMessage;

namespace hotelBooking.Application.Features.Users.Queries.GetPaginatedUser
{
    public class GetUserDetailsPaginatedQueryHandler : IRequestHandler<GetUserDetailsPaginatedQuery, ResponseModel<UserDetailsPaginationDtos>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public GetUserDetailsPaginatedQueryHandler(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }
        public async Task<ResponseModel<UserDetailsPaginationDtos>> Handle(GetUserDetailsPaginatedQuery request, CancellationToken cancellationToken)
        {
            var data = await _repositoryManager.userDetailsRepository.GetAllUserPaginatedAsync(request.PaginationSetting, request);
            return new ResponseModel<UserDetailsPaginationDtos>()
            {
                Data = data,
                Succeeded = true,
                Message = MessageConstants.Fetched
            };
        }
    }
}
