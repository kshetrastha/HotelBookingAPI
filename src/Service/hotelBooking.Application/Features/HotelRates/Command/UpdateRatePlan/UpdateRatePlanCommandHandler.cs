using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan
{
    public class UpdateRatePlanCommandHandler : IRequestHandler<UpdateRatePlanCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly IScheduledTaskService _scheduledTaskService;

        public UpdateRatePlanCommandHandler(IRepositoryManager repository, IMapper mapper, IMediator mediator, IScheduledTaskService scheduledTaskService)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
            _scheduledTaskService = scheduledTaskService;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRatePlanCommand request, CancellationToken cancellationToken)
        {
            await _repository.ratePlanRepository.UpdateRatePlan(request);
            _scheduledTaskService.UpdateHotelView();

            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Rate")
            };
        }
    }
}
