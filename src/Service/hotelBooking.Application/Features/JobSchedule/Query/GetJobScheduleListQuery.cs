using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.settings;
using MediatR;

namespace hotelBooking.Application.Features.JobSchedule.Query
{
    public class GetJobScheduleListQuery : IRequest<ResponseModel<List<JobSchedulesDto>>>
    {
    }

    public class GetJobScheduleListQueryHandler : IRequestHandler<GetJobScheduleListQuery, ResponseModel<List<JobSchedulesDto>>>
    {
        private readonly IRepositoryManager _repository;

        public GetJobScheduleListQueryHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<List<JobSchedulesDto>>> Handle(GetJobScheduleListQuery request, CancellationToken cancellationToken)
        {
            var entities = _repository.jobSchedulesRepository.FindByCondition(x => !x.IsDeleted, false);
            var data = entities.Select(e => new JobSchedulesDto
            {
                Id = e.Id,
                JobName = e.JobName,
                JobKey = e.JobKey,
                CronExpression = e.CronExpression,
                Description = e.Description,
                IsActive = e.IsActive
            }).ToList();

            return new ResponseModel<List<JobSchedulesDto>>
            {
                Data = data,
                Message = "fetched",
                Succeeded = true
            };
        }
    }
}
