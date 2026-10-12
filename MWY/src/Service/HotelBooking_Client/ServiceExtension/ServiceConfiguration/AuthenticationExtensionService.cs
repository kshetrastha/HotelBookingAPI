using HotelBooking_Client.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace HotelBooking_Client.ServiceExtension.ServiceConfiguration
{
    public static class AuthenticationExtensionService
    {
        public static IServiceCollection AddAuthenticationService(this IServiceCollection services)
        {
            services.AddAuthentication(
                options =>
                {
                    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                }).AddCookie(
                options =>
                {
                    options.Cookie.Name = ".client";
                    options.ExpireTimeSpan = TimeSpan.FromDays(1);
                    options.SlidingExpiration = true;
                    options.AccessDeniedPath = "/Home/Error";
                    options.LogoutPath = new PathString("/Home/LogOut");
                    options.LoginPath = "/Account/Login";
                    options.Events = new CookieAuthenticationEvents ///// --> Refresh token and add into claims
                    {
                        OnValidatePrincipal = async context =>
                        {
                            // Refresh token logic here
                            var replacementUser = await UpdateRefreshTokenMiddleware.RefreshTokenMiddleware(context.HttpContext.RequestServices, context.Principal);
                            if (replacementUser != null)
                            {
                                context.ReplacePrincipal(replacementUser);
                                context.ShouldRenew = true; 
                            }
                        }
                    };
                });
            return services;
        }
    }
}
