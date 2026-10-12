using Application.Interface;
using Application.ServiceExtension;
using System.Security.Claims;

namespace Application.Middleware
{
    public static class UpdateRefreshTokenMiddleware
    {
        public static async Task<ClaimsPrincipal> RefreshTokenMiddleware(IServiceProvider serviceProvider, ClaimsPrincipal user)
        {
            var _client = serviceProvider.GetService<IClientService>();
            var userId = user.GetUserId();
            if (userId != null)
            {
                return await _client.Renewtoken(user);
            }
            return null;
        }
    }
}
