using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteClientType
{
    public class DeleteClientTypeCommandHandler : IRequestHandler<DeleteClientTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteClientTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteClientTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.clientTypeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
