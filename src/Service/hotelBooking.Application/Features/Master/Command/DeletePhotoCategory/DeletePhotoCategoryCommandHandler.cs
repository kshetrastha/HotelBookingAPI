using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeletePhotoCategory
{
    public class DeletePhotoCategoryCommandHandler : IRequestHandler<DeletePhotoCategoryCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeletePhotoCategoryCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeletePhotoCategoryCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.photocategoryRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
