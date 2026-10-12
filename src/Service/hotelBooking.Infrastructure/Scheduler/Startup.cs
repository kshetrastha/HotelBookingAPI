using hotelBooking.Infrastructure.Scheduler.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler
{
    public static class Startup
    {
        public static IServiceCollection QuartzSetup(this IServiceCollection services)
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


                // for Sync city and hotel from travel affiliates
                var hotelJobKey = new JobKey("TravelAffiliateHotelSearchJob");
                q.AddJob<TravelAffiliateHotelSearchJob>(opts => opts.WithIdentity(hotelJobKey).StoreDurably())
                ;

                q.AddTrigger(opts => opts
                    .ForJob(hotelJobKey)
                    .WithIdentity("TravelAffiliateHotelSearchJob-trigger")
                    .WithCronSchedule(
                        "0 0 0 * * ?",
                          //"0 0/5 * * * ?",
                        x => x.InTimeZone(TimeZoneInfo.Local)
                    ));

                // for sync hotel details from travel affiliates (once a week)
                var hotelDetailJobKey = new JobKey("TravelAffiliateHotelDetailJob");
                q.AddJob<TravelAffiliateHotelDetailJob>(opts => opts.WithIdentity(hotelDetailJobKey));
            q.AddTrigger(opts => opts
                .ForJob(hotelDetailJobKey)
                .WithIdentity("TravelAffiliateHotelDetailJob-trigger")
               .WithCronSchedule("0 0 0 1/15 * ?", x => x.InTimeZone(TimeZoneInfo.Local)));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
            return services;
        }
    }
}
