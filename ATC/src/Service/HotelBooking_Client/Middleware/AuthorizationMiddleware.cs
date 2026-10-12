using Microsoft.AspNetCore.Authorization;

namespace HotelBooking_Client.Middleware
{
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthorizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint != null)
            {
                var attributes = endpoint.Metadata.OfType<IAuthorizeData>().ToList();

                if (attributes.Any() && !context.User.Identity.IsAuthenticated)
                {
                    // Capture the original URL
                    var returnUrl = context.Request.Path + context.Request.QueryString;
                    var loginUrl = $"/Account/Login?ReturnUrl={Uri.EscapeDataString(returnUrl)}";

                    context.Response.Redirect(loginUrl);
                    return;
                }
            }

            // Call the next middleware in the pipeline
            await _next(context);
        }
    }

}
