using hotelBooking.Application.Contracts.Infrastructure.TravelPrologue;
using hotelBooking.Infrastructure.Scheduler.Jobs;
using hotelBooking.Shared.ConfigurationModels;
using hotelBooking.Shared.TravelPrologueModel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler
{
    public static class Startup
    {
        public static IServiceCollection QuartzSetup(this IServiceCollection services, IConfiguration config)
        {

            services.AddQuartz(q =>
            {
                // Register an IJobFactory to create jobs from DI container.
                q.UseMicrosoftDependencyInjectionJobFactory();

                var jobKey = new JobKey("UpdateViewJob");

                // Register the job with the DI container
                q.AddJob<UpdateViewJob>(opts => opts.WithIdentity(jobKey));
                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity("UpdateViewJob-trigger")
                    .WithCronSchedule("59 59 11 L 12 ? *")  /*At 59:59 on Last day of December(12)*/
                    //.WithCronSchedule("0 0 0 1/1 * ? *")  /*Everyday at 12 am*/
                    //.WithCronSchedule("0/5 * * * * ?")  /*Every 5 second*/
                    );


                // Travel Affiliate (Travel Prologue) sync. Schedules come from TravelPrologueSettings:Sync.
                // Full: cities + hotel list + content + prices. Price: prices only. Manual runs use the full job key.
                var sync = config.GetSection(nameof(TravelPrologueSettings)).Get<TravelPrologueSettings>()?.Sync
                           ?? new TravelAffiliateSyncSettings();

                var fullSyncKey = new JobKey(TravelAffiliateSyncJobKeys.FullSync);
                q.AddJob<TravelAffiliateSyncJob>(opts => opts.WithIdentity(fullSyncKey).StoreDurably()
                    .UsingJobData(TravelAffiliateSyncJob.StepsKey, string.Join(",", TravelAffiliateSyncStep.All)));
                q.AddTrigger(opts => opts
                    .ForJob(fullSyncKey)
                    .WithIdentity($"{TravelAffiliateSyncJobKeys.FullSync}-trigger")
                    .WithCronSchedule(sync.FullSyncCron, x => x.InTimeZone(TimeZoneInfo.Local)));

                var priceSyncKey = new JobKey(TravelAffiliateSyncJobKeys.PriceSync);
                q.AddJob<TravelAffiliateSyncJob>(opts => opts.WithIdentity(priceSyncKey).StoreDurably()
                    .UsingJobData(TravelAffiliateSyncJob.StepsKey, string.Join(",", TravelAffiliateSyncStep.PriceOnly)));
                q.AddTrigger(opts => opts
                    .ForJob(priceSyncKey)
                    .WithIdentity($"{TravelAffiliateSyncJobKeys.PriceSync}-trigger")
                    .WithCronSchedule(sync.PriceSyncCron, x => x.InTimeZone(TimeZoneInfo.Local)));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            return services;
        }
    }
}
