using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.settings;
using MediatR;

namespace hotelBooking.Application.Features.JobSchedule.Query
{
    public class GetJobScheduleByIdQuery : IRequest<ResponseModel<JobSchedulesDto>>
    {
        public Guid Id { get; set; }
    }

    public class GetJobScheduleByIdQueryHandler : IRequestHandler<GetJobScheduleByIdQuery, ResponseModel<JobSchedulesDto>>
    {
        private readonly IRepositoryManager _repo;

        public GetJobScheduleByIdQueryHandler(IRepositoryManager repo)
        {
            _repo = repo;
        }

        public async Task<ResponseModel<JobSchedulesDto>> Handle(GetJobScheduleByIdQuery request, CancellationToken cancellationToken)
        {
            var data = _repo.jobSchedulesRepository.FindById(request.Id);
            if (data == null)
            {
                return new ResponseModel<JobSchedulesDto>
                {
                    Succeeded = false,
                    Message = "Not found"
                };
            }

            return new ResponseModel<JobSchedulesDto>
            {
                Succeeded = true,
                Message = "Data fetched",
                Data = new JobSchedulesDto
                {
                    Id = data.Id,
                    JobName = data.JobName,
                    JobKey = data.JobKey,
                    CronExpression = data.CronExpression,
                    Description = data.Description,
                    IsActive = data.IsActive
                }
            };
        }
    }
}
