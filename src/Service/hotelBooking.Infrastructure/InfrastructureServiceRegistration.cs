using DinkToPdf;
using DinkToPdf.Contracts;
using hotelBooking.Application.Common.Caching;
using hotelBooking.Application.Contracts.Infrastructure.Common;
using hotelBooking.Application.Contracts.Infrastructure.Email;
using hotelBooking.Application.Contracts.Infrastructure.PaymentIntegrations;
using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Application.Contracts.Persistence.AppClients;
using hotelBooking.Application.Contracts.Persistence.Authentication;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Contracts.Persistence.FrontDesk;
using hotelBooking.Application.Contracts.Persistence.MarketData;
using hotelBooking.Application.Contracts.Persistence.Region;
using hotelBooking.Application.Contracts.Persistence.Roles;
using hotelBooking.Application.Contracts.Persistence.Setting;
using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Infrastructure.Auth;
using hotelBooking.Infrastructure.Common.AppClients;
using hotelBooking.Infrastructure.Common.Caching;
using hotelBooking.Infrastructure.Infrastructure.PaymentIntegrations;
using hotelBooking.Infrastructure.Infrastructure.TravelPrologue;
using hotelBooking.Infrastructure.Middlewares;
using hotelBooking.Infrastructure.Middlewares.CurrencyMiddlewareSetup;
using hotelBooking.Infrastructure.Middlewares.ExceptionMiddlewareSetup;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Configuration;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.Initialization;
using hotelBooking.Infrastructure.Repositories.Authentication;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Infrastructure.Repositories.Common;
using hotelBooking.Infrastructure.Repositories.Cregis;
using hotelBooking.Infrastructure.Repositories.Forex;
using hotelBooking.Infrastructure.Repositories.FrontDesk;
using hotelBooking.Infrastructure.Repositories.MarketData;
using hotelBooking.Infrastructure.Repositories.Region;
using hotelBooking.Infrastructure.Repositories.Roles;
using hotelBooking.Infrastructure.Repositories.ScheduledTask;
using hotelBooking.Infrastructure.Repositories.Scheduler;
using hotelBooking.Infrastructure.Repositories.Setting;
using hotelBooking.Infrastructure.Repositories.TravelPrologues;
using hotelBooking.Infrastructure.Repositories.UserDetails;
using hotelBooking.Infrastructure.Scheduler;
using hotelBooking.Infrastructure.Service.Common;
using hotelBooking.Infrastructure.Service.Email;
using hotelBooking.Shared.ConfigurationModels;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace hotelBooking.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            return services
                .AddAuth(config)
                .AddMemoryCache()
                .AddExceptionMiddleware()
                .AddConfiguration(config)
                .AddPersistence(config)
                .AddServices()
                .QuartzSetup(config);
        }

        public static async Task InitializeDatabasesAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
        {
            // Create a new scope to retrieve scoped services
            using var scope = services.CreateScope();

            await scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>()
                .InitializeDatabasesAsync(cancellationToken);
        }
        public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder builder, IConfiguration config) =>
         builder
         .UseExceptionMiddleware()
         .UseCurrentUser()
            .UseCurrency()
            .UseAppClientMiddleware();
        internal static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IRepositoryManager, RepositoryManager>();
            services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();
            services.AddScoped<IRegionRepository, RegionRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ICacheService, LocalCacheService>();
            services.AddScoped<ICacheKeyService, CacheKeyService>();
            services.AddScoped<IJobScheduleService, JobScheduleService>();
            services.AddScoped<ISenangPayService, SenangPayService>();
            services.AddScoped<ICregisService, CregisService>();
            services.AddScoped<IUtilitiesService, UtilitiesService>();
            services.AddScoped<IFrontDeskService, FrontDeskService>();
            services.AddScoped<IScheduledTaskService, ScheduledTaskService>();
            services.AddScoped<ITravelPrologueService, TravelPrologueService>();
            services.AddScoped<ITravelAffiliateSyncService, TravelAffiliateSyncService>();
            services.AddScoped<IApplicationRefreshTokenRepository, ApplicationRefreshTokenRepository>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddTransient<IEmailTemplateService, EmailTemplateService>();
            services.AddTransient<IBookingEmailService, BookingEmailService>();
            services.AddTransient<IDexScreenerGateway, DexScreenerGateway>();
            services.AddTransient<ICregisPaymentRepository, CregisPaymentRepository>();
            services.AddTransient<IClientGVCTokenAddressRepository, ClientGVCTokenAddressRepository>();
            services.AddTransient<ICregisCheckoutGateway, CregisCheckoutGateway>();
            services.AddTransient<ICregisPaymentLogRepository, CregisPaymentLogRepository>();
            services.AddScoped<ITravelAffiliateHotelRepository, TravelAffiliateHotelRepository>();
            services.AddScoped<IRequestCurrencyService, RequestCurrencyService>();
            services.AddScoped<IAppClientContext, AppClientContext>();
            services.AddScoped<ITenantRepository, TenantRepository>();
            services.AddScoped<ITravelAffiliateHotelDetailRepository, TravelAffiliateHotelDetailRepository>();
            services.AddScoped<ITravelAffiliateSyncRunRepository, TravelAffiliateSyncRunRepository>();

            services.AddTransient<AppClientResolutionMiddleware>();

            services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
            return services;
        }

        #region Register middle ware
        internal static IServiceCollection AddExceptionMiddleware(this IServiceCollection services) =>
      services.AddScoped<ExceptionMiddleware>();
        internal static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app) =>
            app.UseMiddleware<ExceptionMiddleware>()
            ;

        internal static IApplicationBuilder UseCurrency(this IApplicationBuilder app) =>
           app.UseMiddleware<CurrencyMiddleware>();
        internal static IApplicationBuilder UseAppClientMiddleware(this IApplicationBuilder app) =>
           app.UseMiddleware<AppClientResolutionMiddleware>();
        #endregion

        internal static IServiceCollection AddConfiguration(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<SenangPay>(config.GetSection(nameof(SenangPay)));
            services.Configure<CregisSetting>(config.GetSection(nameof(CregisSetting)));
            services.Configure<EmailConfigurations>(config.GetSection(nameof(EmailConfigurations)));
            services.Configure<TravelPrologueSettings>(config.GetSection(nameof(TravelPrologueSettings)));
            services.Configure<AppClientOptions>(config.GetSection(AppClientOptions.SectionName));
            var travelPrologueSettings = config.GetSection(nameof(TravelPrologueSettings)).Get<TravelPrologueSettings>()
                ?? new TravelPrologueSettings();
            services.AddHttpClient(nameof(TravelPrologueService), client =>
            {
                //client.BaseAddress = new Uri(travelPrologueSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(travelPrologueSettings.TimeoutSeconds);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            });

            return services;
        }

        internal static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration config)
        {
            var databaseSettings = config.GetSection(nameof(DatabaseSettings)).Get<DatabaseSettings>();
            string? rootConnectionString = databaseSettings.ConnectionString;
            services.AddDbContext<RepositoryContext>(options => options.UseSqlServer(rootConnectionString, e =>
                     e.MigrationsAssembly("hotelBooking.API")))
                .AddTransient<IDatabaseInitializer, DatabaseInitializer>()
                .AddTransient<ApplicationDbInitializer>()
                .AddTransient<ApplicationDbSeeder>()
                .AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
            return services;
        }


    }
}
