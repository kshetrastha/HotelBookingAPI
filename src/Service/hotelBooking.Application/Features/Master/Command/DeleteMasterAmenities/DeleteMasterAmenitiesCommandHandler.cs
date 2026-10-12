using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterAmenities
{
    public class DeleteMasterAmenitiesCommandHandler : IRequestHandler<DeleteMasterAmenitiesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteMasterAmenitiesCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteMasterAmenitiesCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if(await _repository.masterAmenitiesRepository.DeleteAmenities(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? MessageConstants.Deleted : MessageConstants.Error
            };
        }
    }
}
