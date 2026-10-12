using FormHelper;
using HotelBooking_Client.Middleware;

namespace HotelBooking_Client.ServiceExtension
{
    public static class ConfigBuilder
    {
        public static IApplicationBuilder ConfigureBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseRouting();
            app.UseSession();
            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseFormHelper();
            app.UseAuthorization();
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<AuthorizationMiddleware>();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Dashboard}/{action=Index}/{id?}");
            });

            return app;
        }

    }
}
