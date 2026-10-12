using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteBoardBasis
{
    public class DeleteBoardBasisCommandHandler : IRequestHandler<DeleteBoardBasisCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteBoardBasisCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteBoardBasisCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.boardBasisRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };

        }
    }
}
