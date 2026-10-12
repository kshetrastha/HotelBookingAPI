using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.UpdateInventory
{
    public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand, ResponseModel<string>>
    {
        private readonly string _message = "Updated successfully.";
        private readonly IRepositoryManager _repository;
        private readonly IMapper _mapper;

        public UpdateInventoryCommandHandler(IRepositoryManager repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<ResponseModel<string>> Handle(UpdateInventoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var data = _mapper.Map<IEnumerable<BeddingRoomTypeMatrix>>(request.InventoryList);
                await _repository.inventoryRepository.UpdateStatus(data);
                await _repository.SaveAsync();
                return new ResponseModel<string>
                {
                    Succeeded = true,
                    Message = _message
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
