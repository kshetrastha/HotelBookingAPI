using hotelBooking.Application.Common.AppSession;
using hotelBooking.Infrastructure.Auth.Interface;
using hotelBooking.Shared.Authorization;
using hotelBooking.Shared.Extensions;
using System.Security.Claims;

namespace hotelBooking.Infrastructure.Common.AppSession
{
    public class CurrentUser : ICurrentUser, ICurrentUserInitializer
    {
        private ClaimsPrincipal? _user;

        public string? Name => _user?.Identity?.Name;

        private Guid _userId = Guid.Empty;

        public Guid GetUserId() =>
            IsAuthenticated()
                ? Guid.Parse(_user?.GetUserId() ?? Guid.Empty.ToString())
                : _userId;

        public string? GetUserEmail() =>
            IsAuthenticated()
                ? _user!.GetEmail()
                : string.Empty;

        public bool IsAuthenticated() =>
            _user?.Identity?.IsAuthenticated is true;

        public IEnumerable<Claim>? GetUserClaims() =>
            _user?.Claims;

        public void SetCurrentUser(ClaimsPrincipal user)
        {
            if (_user != null)
            {
                throw new Exception("Method reserved for in-scope initialization");
            }

            _user = user;
        }

        public void SetCurrentUserId(string userId)
        {
            if (_userId != Guid.Empty)
            {
                throw new Exception("Method reserved for in-scope initialization");
            }

            if (!string.IsNullOrEmpty(userId))
            {
                _userId = Guid.Parse(userId);
            }
        }

        public decimal GetLoyaltyPoint()
        {
            string stringData = IsAuthenticated() ? _user?.GetLoyaltyPoint() : "0.0";
            return decimal.Parse(stringData ?? "0.0");
        }
    }
}
