using FrontDesk.Interface.Common;
using FrontDesk.ServiceExtension;
using System.Security.Claims;

namespace FrontDesk.Middleware;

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
