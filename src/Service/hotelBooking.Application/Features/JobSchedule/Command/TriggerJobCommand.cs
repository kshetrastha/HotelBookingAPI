using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Scheduler;
using MediatR;

namespace hotelBooking.Application.Features.JobSchedule.Command
{
    public class TriggerJobCommand : IRequest<ResponseModel<string>>
    {
        public string JobKey { get; set; }
    }

    public class TriggerJobCommandHandler : IRequestHandler<TriggerJobCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IJobScheduleService _jobScheduleService;

        public TriggerJobCommandHandler(
            IRepositoryManager repositoryManager,
            IJobScheduleService jobScheduleService)
        {
            _repositoryManager = repositoryManager;
            _jobScheduleService = jobScheduleService;
        }

        public async Task<ResponseModel<string>> Handle(TriggerJobCommand request, CancellationToken cancellationToken)
        {
            var schedule = await _repositoryManager.jobSchedulesRepository.GetByJobKey(request.JobKey);
            if (schedule == null)
            {
                return new ResponseModel<string>
                {
                    Succeeded = false,
                    Message = $"No job schedule found with key '{request.JobKey}'."
                };
            }
            try
            {
                await _jobScheduleService.TriggerJob(request.JobKey);

            }
            catch (Exception ex)
            {
                return new ResponseModel<string>
                {
                    Data = null,
                    Succeeded = false,
                    Message = $"Job '{request.JobKey}' triggered failed."
                };
            }

            return new ResponseModel<string>
            {
                Data = null,
                Succeeded = true,
                Message = $"Job '{request.JobKey}' triggered successfully."
            };
        }
    }
}
