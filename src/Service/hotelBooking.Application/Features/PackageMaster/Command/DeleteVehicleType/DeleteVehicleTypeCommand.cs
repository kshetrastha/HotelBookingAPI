using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.DeleteVehicleType;
public class DeleteVehicleTypeCommand : IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}

public class DeleteVehicleTypeCommandHandler : IRequestHandler<DeleteVehicleTypeCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;

    public DeleteVehicleTypeCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(DeleteVehicleTypeCommand request, CancellationToken cancellationToken)
    {
        bool status = false;
        if (await _repository.vehicleTypeRepository.Delete(request.Id) > 0)
            status = true;
        return new ResponseModel<string>()
        {
            Succeeded = status,
            Message = status ? MessageConstants.Deleted : MessageConstants.Error
        };
    }
}
