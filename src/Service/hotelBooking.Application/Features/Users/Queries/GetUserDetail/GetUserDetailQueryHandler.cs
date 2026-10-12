using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetUserDetail
{
    public class GetUserDetailQueryHandler : IRequestHandler<GetUserDetailQuery, ResponseModel<UserDetailsDtos>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public GetUserDetailQueryHandler(IRepositoryManager repositoryManager, ICurrentUser currentUser, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<ResponseModel<UserDetailsDtos>> Handle(GetUserDetailQuery request, CancellationToken cancellationToken)
        {
            var userDetail = await _repositoryManager.userDetailsRepository.GetUserDetailByIdAsync(_currentUser.GetUserId());
            var data = _mapper.Map<UserDetailsDtos>(userDetail);
            return new ResponseModel<UserDetailsDtos>
            {
                Data = data,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
