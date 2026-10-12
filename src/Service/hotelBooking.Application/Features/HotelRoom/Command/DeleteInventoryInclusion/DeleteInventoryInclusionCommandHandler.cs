using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryInclusion
{
    public class DeleteInventoryInclusionCommandHandler : IRequestHandler<DeleteInventoryInclusionCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteInventoryInclusionCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteInventoryInclusionCommand request, CancellationToken cancellationToken)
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
