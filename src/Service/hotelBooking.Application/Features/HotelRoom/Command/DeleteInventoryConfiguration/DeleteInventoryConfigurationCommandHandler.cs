using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryConfiguration
{
    public class DeleteInventoryConfigurationCommandHandler : IRequestHandler<DeleteInventoryConfigurationCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteInventoryConfigurationCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteInventoryConfigurationCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.inventoryRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
