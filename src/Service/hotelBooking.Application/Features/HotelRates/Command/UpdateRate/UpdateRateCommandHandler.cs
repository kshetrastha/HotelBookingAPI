using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.UpdateRate
{
    public class UpdateRateCommandHandler : IRequestHandler<UpdateRateCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IJobScheduleService _scheduler;

        public UpdateRateCommandHandler(IRepositoryManager repository, IMapper mapper, IJobScheduleService scheduler)
        {
            _repository = repository;
            _mapper = mapper;
            _scheduler = scheduler;
        }

        public async Task<ResponseModel<string>> Handle(UpdateRateCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<Rate>(request);
            await _repository.rateRepository.AddUpdateBasedOnCondition(data);
            await _repository.SaveAsync();

            _scheduler.RefreshViewTrigger();
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Rate")
            };
        }
    }
}
