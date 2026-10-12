using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Scheduler;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateInventoryDetail
{
    public class UpdateInventoryDetailCommandHandler : IRequestHandler<UpdateInventoryDetailCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;
        private readonly IJobScheduleService _scheduler;

        public UpdateInventoryDetailCommandHandler(IRepositoryManager repository, IMapper mapper, IJobScheduleService scheduler)
        {
            _repository = repository;
            _mapper = mapper;
            _scheduler = scheduler;
        }
        public async Task<ResponseModel<string>> Handle(UpdateInventoryDetailCommand request, CancellationToken cancellationToken)
        {
            var data = _mapper.Map<BeddingRoomTypeMatrix>(request);
            _repository.inventoryRepository.Update(data);
            await _repository.SaveAsync();
            _scheduler.RefreshViewTrigger();
            return new ResponseModel<string>(true, MessageConstants.UpdatedSuccess("Inventory"), string.Empty);
        }
    }
}
