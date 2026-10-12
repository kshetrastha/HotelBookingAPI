using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteRoomAmenities
{
    public class DeleteRoomAmenitiesCommandHandler : IRequestHandler<DeleteRoomAmenitiesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;

        public DeleteRoomAmenitiesCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }

        public async Task<ResponseModel<string>> Handle(DeleteRoomAmenitiesCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.roomAmenitiesRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
