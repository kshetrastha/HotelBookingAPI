using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteBeddingType
{
    public class DeleteBeddingTypeCommandHandler : IRequestHandler<DeleteBeddingTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteBeddingTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteBeddingTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.beddingTypeRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
