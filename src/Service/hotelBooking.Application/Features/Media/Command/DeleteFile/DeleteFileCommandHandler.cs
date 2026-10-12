using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Media.Command.DeleteFile
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteFileCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            await _repository.mediaRepository.Delete(request.Id);
            return new ResponseModel<string>
            {
                Succeeded = true,
            };
        }
    }
}
