using hotelBooking.Application.Contracts.Persistence.TravelPrologues;
using Quartz;

namespace hotelBooking.Infrastructure.Scheduler.Jobs
{
    [DisallowConcurrentExecution]
    public class TravelAffiliateHotelSearchJob : IJob
    {
        private readonly ITravelAffiliateHotelRepository _travelAffiliateHotelRepository;
        public TravelAffiliateHotelSearchJob(ITravelAffiliateHotelRepository travelAffiliateHotelRepository)
        {
            _travelAffiliateHotelRepository = travelAffiliateHotelRepository;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            await _travelAffiliateHotelRepository.RefreshHotelFromApi();
        }
    }
}
