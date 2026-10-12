using AutoMapper;
using MediatR;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;

namespace hotelBooking.Application.Features.Users.Queries.GetUserList
{
    public class GetUserListQueryHandler : IRequestHandler<GetUserListQuery, List<UserDetailsDtos>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public GetUserListQueryHandler(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }

        public async Task<List<UserDetailsDtos>> Handle(GetUserListQuery request, CancellationToken cancellationToken)
        {
            return _mapper.Map<List<UserDetailsDtos>>(await _repositoryManager.userDetailsRepository.GetAllAsync());
        }
    }
}
