using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Domain.Entities.Settings.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.JobSchedule.Command
{
    public class AddUpdateJobScheduleCommand : IRequest<ResponseModel<string>>
    {
        public Guid? Id { get; set; }
        public string JobName { get; set; }
        public string JobKey { get; set; }
        public string CronExpression { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class AddUpdateJobScheduleCommandHandler : IRequestHandler<AddUpdateJobScheduleCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IJobScheduleService _jobScheduleService;

        public AddUpdateJobScheduleCommandHandler(IRepositoryManager repositoryManager, IJobScheduleService jobScheduleService)
        {
            _repositoryManager = repositoryManager;
            _jobScheduleService = jobScheduleService;
        }

        public async Task<ResponseModel<string>> Handle(AddUpdateJobScheduleCommand request, CancellationToken cancellationToken)
        {
            if (request.Id != null && request.Id != Guid.Empty)
            {
                var data = _repositoryManager.jobSchedulesRepository.FindById(request.Id.Value);
                if (data != null)
                {
                    data.JobName = request.JobName;
                    data.JobKey = request.JobKey;
                    data.CronExpression = request.CronExpression;
                    data.Description = request.Description;
                    data.IsActive = request.IsActive;
                    _repositoryManager.jobSchedulesRepository.Update(data);
                    await _repositoryManager.SaveAsync();
                }
                else
                {
                    return new ResponseModel<string>
                    {
                        Data = null,
                        Message = "Job Schedule saved successfully.",
                        Succeeded = true
                    };
                }
            }
            else
            {
                var data = new JobSchedules
                {
                    JobName = request.JobName,
                    JobKey = request.JobKey,
                    CronExpression = request.CronExpression,
                    Description = request.Description,
                    IsActive = request.IsActive
                };
                await _repositoryManager.jobSchedulesRepository.AddAsync(data);
            }

            try
            {
                if (request.IsActive)
                {
                    await _jobScheduleService.UpdateJobSchedule(request.JobKey, request.CronExpression);
                }
            }
            catch (Exception ex)
            {

            }

            return new ResponseModel<string>
            {
                Data = null,
                Message = "Job Schedule saved successfully.",
                Succeeded = true
            };
        }
    }
}
