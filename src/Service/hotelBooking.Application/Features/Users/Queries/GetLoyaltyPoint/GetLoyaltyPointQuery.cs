using hotelBooking.Application.Common.Model;
using MediatR;

namespace hotelBooking.Application.Features.Users.Queries.GetLoyaltyPoint
{
    public class GetLoyaltyPointQuery : IRequest<ResponseModel<string>>
    {
        public Guid UserId { get; set; }
    }
}
