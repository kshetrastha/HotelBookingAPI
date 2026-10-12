using MediatR;
using hotelBooking.Application.Common.Model;
using hotelBooking.Shared.Enumerations;

namespace hotelBooking.Application.Features.Users.Commands.CreateUserDetails
{
    public class CreateUserDetailsCommand :IRequest<ResponseModel<string>>
    {
        public string AspNetUserId { get; set; } = null!;

        public string? FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string? LastName { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public Status Status { get; set; }
    }
}
