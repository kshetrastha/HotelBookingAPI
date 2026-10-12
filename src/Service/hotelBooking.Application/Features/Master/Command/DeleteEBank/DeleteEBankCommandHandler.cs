using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteEBank
{
    public class DeleteEBankCommandHandler : IRequestHandler<DeleteEBankCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteEBankCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteEBankCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.eBankRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
