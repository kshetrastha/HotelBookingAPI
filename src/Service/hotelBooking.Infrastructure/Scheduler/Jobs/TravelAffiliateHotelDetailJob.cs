using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    public class TravelAffiliateHotelDetailJob : IJob
    {
        private readonly ITravelAffiliateHotelDetailRepository _travelAffiliateHotelDetailRepo;
        public TravelAffiliateHotelDetailJob(ITravelAffiliateHotelDetailRepository travelAffiliateHotelDetailRepo)
        {
            _travelAffiliateHotelDetailRepo = travelAffiliateHotelDetailRepo;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            await _travelAffiliateHotelDetailRepo.RefreshHotelDetailFromApi();
        }
    }
}
