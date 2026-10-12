using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterRoomType
{
    public class DeleteMasterRoomTypeCommandHandler : IRequestHandler<DeleteMasterRoomTypeCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteMasterRoomTypeCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteMasterRoomTypeCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.roomTypeRepository.DeleteRoomType(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
