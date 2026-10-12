using System.Security.Claims;

namespace hotelBooking.Application.Common.AppSession
{
    public interface ICurrentUser
    {
        string? Name { get; }
        Guid GetUserId();
        string? GetUserEmail();
        bool IsAuthenticated();
        decimal GetLoyaltyPoint();
        IEnumerable<Claim>? GetUserClaims();
    }
}
