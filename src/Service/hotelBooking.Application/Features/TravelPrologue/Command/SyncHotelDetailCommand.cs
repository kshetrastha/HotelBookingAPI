using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Scheduler;
using MediatR;

namespace hotelBooking.Application.Features.TravelPrologue.Command
{
    public class SyncHotelDetailCommand : IRequest<ResponseModel<string>>
    {
    }

    public class SyncHotelDetailCommandHandler : IRequestHandler<SyncHotelDetailCommand, ResponseModel<string>>
    {
        private readonly IJobScheduleService _scheduler;
        public SyncHotelDetailCommandHandler(IJobScheduleService scheduler)
        {
            _scheduler = scheduler;
        }

        public async Task<ResponseModel<string>> Handle(SyncHotelDetailCommand request, CancellationToken cancellationToken)
        {
            await _scheduler.TriggerHotelDetailSync();
            return new ResponseModel<string>
            {
                Data = "Hotel Detail Sync Job Triggered",
                Succeeded = true,
                Message = "Hotel Detail Sync Job Triggered"
            };
        }
    }
}
