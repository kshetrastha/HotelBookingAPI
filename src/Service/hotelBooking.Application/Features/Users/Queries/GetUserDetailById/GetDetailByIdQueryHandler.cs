using AutoMapper;
using hotelBooking.Application.Common.AppSession;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Users.Queries.GetUserDetail;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Users.Queries.GetUserDetailById
{
    public class GetDetailByIdQueryHandler : IRequestHandler<GetDetailByIdQuery, ResponseModel<UserDetailsModel>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly ICurrentUser _currentUser;
        private readonly IMapper _mapper;

        public GetDetailByIdQueryHandler(IRepositoryManager repositoryManager, ICurrentUser currentUser, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _currentUser = currentUser;
            _mapper = mapper;
        }

        public async Task<ResponseModel<UserDetailsModel>> Handle(GetDetailByIdQuery request, CancellationToken cancellationToken)
        {
            var userDetail = await _repositoryManager.userDetailsRepository.GetUserDetail(request);
            return new ResponseModel<UserDetailsModel>
            {
                Data = userDetail,
                Succeeded = true,
                Message = "Fetched Successfully."
            };
        }
    }
}
