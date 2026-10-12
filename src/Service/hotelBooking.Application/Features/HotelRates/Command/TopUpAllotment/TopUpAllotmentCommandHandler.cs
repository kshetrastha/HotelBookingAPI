using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.TopUpAllotment
{
    public class TopUpAllotmentCommandHandler : IRequestHandler<TopUpAllotmentCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IScheduledTaskService _scheduledTaskService;

        public TopUpAllotmentCommandHandler(IRepositoryManager repository, IScheduledTaskService scheduledTaskService)
        {
            _repository = repository;
            _scheduledTaskService = scheduledTaskService;
        }

        public async Task<ResponseModel<string>> Handle(TopUpAllotmentCommand request, CancellationToken cancellationToken)
        {
            await _repository.allotmentRepository.TopUpAllotment(request);
            _scheduledTaskService.UpdateHotelView();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Allotment")
            };   
        }
    }
}
