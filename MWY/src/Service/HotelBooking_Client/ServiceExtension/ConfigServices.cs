using FluentValidation;
using FluentValidation.AspNetCore;
using FormHelper;
using HotelBooking_Client.Configuration.ConfigModels;
using HotelBooking_Client.Interface.Common;
using HotelBooking_Client.Interface.IpAPI;
using HotelBooking_Client.Repository.IpApi;
using HotelBooking_Client.ServiceExtension.ServiceConfiguration;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestSharp;
using System.Reflection;

namespace HotelBooking_Client.ServiceExtension
{
    public static class ConfigServices
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration config)
        {
            //services.AddControllersWithViews(). ();
            services.AddAutoMapper(typeof(Program));
            services.AddControllersWithViews(options =>
            {
                //options.Filters.Add<CustomAuthorizeFilter>();
            }).AddFormHelper();
            services.AddMvc();
            services.AddFluentValidationAutoValidation(config =>
            {
                config.DisableDataAnnotationsValidation = true;
            });
            services.AddFluentValidationClientsideAdapters();
            services.AddControllers();
            services.AddAuthenticationService();
            services.AddMemoryCache();
            services.AddSession();
            services.AddHttpContextAccessor();
            services.AddConfiguration(config);
            services.Configure<MvcViewOptions>(options =>
            {
                // Disable hidden checkboxes
                options.HtmlHelperOptions.CheckBoxHiddenInputRenderMode = CheckBoxHiddenInputRenderMode.None;
            });
            services.ConfigureOptions<APISettingsSetup>();
            services.ConfigureOptions<ApplicationSettingSetup>();
            services.AddSingleton<IRestClient, RestClient>();
            services.AddSingleton<IGeoLocationService, GeoLocationService>();

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            });
            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddServices();
            return services;
        }

        internal static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<SenangPay>(config.GetSection(nameof(SenangPay)));
            return services;
        }

        internal static IServiceCollection AddServices(this IServiceCollection services) =>
            services
            .AddServices(typeof(ITransientService), ServiceLifetime.Transient)
            .AddServices(typeof(IScopedService), ServiceLifetime.Scoped);

        internal static IServiceCollection AddServices(this IServiceCollection services, Type interfaceType, ServiceLifetime lifetime)
        {
            var interfaceTypes =
                AppDomain.CurrentDomain.GetAssemblies()
                    .SelectMany(s => s.GetTypes())
                    .Where(t => interfaceType.IsAssignableFrom(t)
                                && t.IsClass && !t.IsAbstract)
                    .Select(t => new
                    {
                        Service = t.GetInterfaces().FirstOrDefault(),
                        Implementation = t
                    })
                    .Where(t => t.Service is not null
                                && interfaceType.IsAssignableFrom(t.Service));
            foreach (var type in interfaceTypes)
            {
                services.AddService(type.Service!, type.Implementation, lifetime);
            }
            return services;
        }

        internal static IServiceCollection AddService(this IServiceCollection services, Type serviceType, Type implementationType, ServiceLifetime lifetime)
            => lifetime switch
            {
                ServiceLifetime.Transient => services.AddTransient(serviceType, implementationType),
                ServiceLifetime.Scoped => services.AddScoped(serviceType, implementationType),
                _ => throw new ArgumentException("Invalid lifeTime", nameof(lifetime))
            };
    }
}
