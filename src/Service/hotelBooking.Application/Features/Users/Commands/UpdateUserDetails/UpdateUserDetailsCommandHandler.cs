using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.UpdateUserDetails
{
    public class UpdateUserDetailsCommandHandler : IRequestHandler<UpdateUserDetailsCommand, ResponseModel<UserDetailsDtos>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        public UpdateUserDetailsCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<UserDetailsDtos>> Handle(UpdateUserDetailsCommand request, CancellationToken cancellationToken)
        {
            var userDetail = await _repository.userDetailsRepository.GetUserDetailByIdAsync(Guid.Parse(request.AspNetUserId));
            userDetail.FirstName = request.FirstName; 
            userDetail.MiddleName = request.MiddleName;
            userDetail.LastName = request.LastName;
            userDetail.Email = request.Email;
            userDetail.IsActive = request.IsActive; 
            _repository.userDetailsRepository.Update(userDetail);
            await _repository.SaveAsync();
            return new ResponseModel<UserDetailsDtos> {
                Succeeded = true,
                Message = "User detail updated successfully",
                Data = _mapper.Map<UserDetailsDtos>(userDetail)
            };
        }
    }
}
