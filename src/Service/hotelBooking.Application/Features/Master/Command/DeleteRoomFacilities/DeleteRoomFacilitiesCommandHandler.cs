using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomFacilities
{
    public class DeleteRoomFacilitiesCommandHandler : IRequestHandler<DeleteRoomFacilitiesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteRoomFacilitiesCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteRoomFacilitiesCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.roomFacilitiesRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
