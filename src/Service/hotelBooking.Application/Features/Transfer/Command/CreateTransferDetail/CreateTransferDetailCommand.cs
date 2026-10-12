using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.CreateTransferDetail;
public class CreateTransferDetailCommand : TransferDetailCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateTransferDetailCommandHandler : IRequestHandler<CreateTransferDetailCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateTransferDetailCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(CreateTransferDetailCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<TransferDetail>(request);
        data.TransferDetailZone = new HashSet<TransferDetailZone>();
        data.VehicleType = new HashSet<TransferVehicleType>();
        foreach (var zonefrom in request.ZoneFromIds)
            data.TransferDetailZone.Add(new TransferDetailZone() { TransferZoneId = zonefrom, IsFromZone = true });
        foreach (var zoneTo in request.ZoneToIds)
            data.TransferDetailZone.Add(new TransferDetailZone() { TransferZoneId = zoneTo, IsFromZone = false });
        foreach (var vehicle in request.VehicleTypeIds)
            data.VehicleType.Add(new TransferVehicleType() { VehicleTypeId = vehicle });

        _repository.transferDetailRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Transfer"),
            Data = data.Id.ToString()
        };
    }
}
