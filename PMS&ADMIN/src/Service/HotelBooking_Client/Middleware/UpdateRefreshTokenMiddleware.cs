using HotelBooking_Client.Interface;
using HotelBooking_Client.ServiceExtension;
using System.Security.Claims;

namespace HotelBooking_Client.Middleware
{
    public static class UpdateRefreshTokenMiddleware
    {

        public static void UseRefreshToken(this IApplicationBuilder app)
        {
            app.Use(async (HttpContext context, Func<Task> next) =>
            {
                var replacementUser = await RefreshTokenMiddleware(context.RequestServices, context.User);
                if (replacementUser != null)
                    context.User = replacementUser;
                await next();
            });
        }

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
