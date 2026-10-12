using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Users.Commands.UpdateUserDetails;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Application.Features.Users.Commands.LockUser
{
    public class UserLockModelCommandHandler : IRequestHandler<UserLockModelCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UserLockModelCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<string>> Handle(UserLockModelCommand request, CancellationToken cancellationToken)
        {
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(request.AspNetUserId));
            userDetail.IsLocked = request.IsLocked;
            _repository.userDetailsRepository.Update(userDetail);
            await _repository.SaveAsync();
            return new ResponseModel<string>
            {
                Succeeded = true,
                Message = "User updated successfully",
            };
        }
    }
}
