using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Command.DeleteChildConfiguration
{
    public class DeleteChildConfigurationCommandHandler : IRequestHandler<DeleteChildConfigurationCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteChildConfigurationCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteChildConfigurationCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.hotelConfigurationRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
