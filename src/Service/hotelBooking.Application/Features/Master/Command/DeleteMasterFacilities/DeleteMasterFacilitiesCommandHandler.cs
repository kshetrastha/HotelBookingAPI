using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using MediatR;

namespace hotelBooking.Application.Features.Master.Command.DeleteMasterFacilities
{
    public class DeleteMasterFacilitiesCommandHandler : IRequestHandler<DeleteMasterFacilitiesCommand, ResponseModel<string>>
    {
        private readonly IRepositoryManager _repository;
        public DeleteMasterFacilitiesCommandHandler(IRepositoryManager repository)
        {
            _repository = repository;
        }
        public async Task<ResponseModel<string>> Handle(DeleteMasterFacilitiesCommand request, CancellationToken cancellationToken)
        {
            bool status = false;
            if (await _repository.facilitiesRepository.Delete(request) > 0)
                status = true;
            return new ResponseModel<string>()
            {
                Succeeded = status,
                Message = status ? "Deleted Successfully." : "Internal server error."
            };
        }
    }
}
