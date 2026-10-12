using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetUserDetailById
{
    public class GetDetailByIdQuery : IRequest<ResponseModel<UserDetailsModel>>
    {
        public required Guid Id { get; set; }
    }
}
