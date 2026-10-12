using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.HotelRates.Command.DeleteChargeables
{
    public class DeleteChargeablesCommandHandler : IRequestHandler<DeleteChargeablesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteChargeablesCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteChargeablesCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.chargeablesRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
