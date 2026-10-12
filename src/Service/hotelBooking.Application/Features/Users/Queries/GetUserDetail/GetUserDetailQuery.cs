using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetUserDetail
{
    public class GetUserDetailQuery : IRequest<ResponseModel<UserDetailsDtos>>
    {
    }
}
