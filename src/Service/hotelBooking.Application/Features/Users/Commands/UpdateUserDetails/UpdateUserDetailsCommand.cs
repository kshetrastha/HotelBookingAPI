using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Commands.UpdateUserDetails
{
    public class UpdateUserDetailsCommand : IRequest<ResponseModel<UserDetailsDtos>>
    {
        public Guid Id { get; set; }
        public string AspNetUserId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string Email { get; set; } = null!;
        public bool IsActive { get; set; } = true;

    }
}
