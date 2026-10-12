using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Models.Users;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace hotelBooking.Application.Features.Users.Commands.ChangePassword
{
    public class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChangePasswordCommandHandler(IRepositoryManager repository, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            _repository = repository;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<ResponseModel<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var data = await _userManager.FindByIdAsync(request.Id);
            _ = data ?? throw new NotFoundException(MessageConstants.NotFoundExceptionMessage("User"));

            var token = await _userManager.GeneratePasswordResetTokenAsync(data);
            var response = await _userManager.ResetPasswordAsync(data, token, request.Password);
            if (!response.Succeeded)
            {
                List<IdentityError> errorList = response.Errors.ToList();
                return new ResponseModel<string>
                {
                    Succeeded = false,
                    Message = string.Join(", ", errorList.Select(e => e.Description)),
                    Errors = errorList.Select(e => e.Code).ToArray(),
                };
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = "Password successfully updated."
            };
        }
    }
}
