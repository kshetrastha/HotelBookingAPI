using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.CreateVehicleType;
public class CreateVehicleTypeCommand : VehicleTypeDto, IRequest<ResponseModel<string>>
{

}

public class CreateVehicleTypeCommandHandler : IRequestHandler<CreateVehicleTypeCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateVehicleTypeCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateVehicleTypeCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<VehicleType>(request);
        data.IsActive = true;
        _repository.vehicleTypeRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Vehicle Type")
        };
    }
}