using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Infrastructure.ScheduledTask;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateSingleAllotment
{
    public class UpdateSingleAllotmentCommandHandler : IRequestHandler<UpdateSingleAllotmentCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IScheduledTaskService _scheduledTaskService;

        public UpdateSingleAllotmentCommandHandler(IRepositoryManager repository, IMapper mapper, IScheduledTaskService scheduledTaskService)
        {
            _repository = repository;
            _mapper = mapper;
            _scheduledTaskService = scheduledTaskService;
        }
        public async Task<ResponseModel<string>> Handle(UpdateSingleAllotmentCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<Allotment>(request);
            await _repository.allotmentRepository.AddUpdateBasedOnCondition(data);
            await _repository.SaveAsync();
            _scheduledTaskService.UpdateHotelView();

            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Allotment")
            };
        }
    }
}
