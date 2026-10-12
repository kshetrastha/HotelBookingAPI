using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.JobSchedule.Command
{
    public class DeleteJobScheduleCommand : IRequest<ResponseModel<string>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteJobScheduleCommandHandler : IRequestHandler<DeleteJobScheduleCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repositoryManager;

        public DeleteJobScheduleCommandHandler(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }

        public async Task<ResponseModel<string>> Handle(DeleteJobScheduleCommand request, CancellationToken cancellationToken)
        {
            var entity = _repositoryManager.jobSchedulesRepository.FindById(request.Id);
            if (entity != null)
            {
                entity.IsDeleted = true;
                await _repositoryManager.jobSchedulesRepository.UpdateAsync(entity);
                await _repositoryManager.SaveAsync();
            }

            return new ResponseModel<string>
            {
                Succeeded = true,
                Message = "Job Schedule deleted successfully."
            };
        }
    }
}
