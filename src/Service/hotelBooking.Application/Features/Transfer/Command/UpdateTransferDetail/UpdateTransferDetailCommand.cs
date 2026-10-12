using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.UpdateTransferDetail;
public class UpdateTransferDetailCommand : TransferDetailCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateTransferDetailCommandHandler : IRequestHandler<UpdateTransferDetailCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public UpdateTransferDetailCommandHandler(IMapper mapper, IRepositoryManager repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(UpdateTransferDetailCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferDetailRepository.GetById(request.Id);
        _mapper.Map(request, data);

        await HandleDetailZone(data, true, request.ZoneFromIds);
        await HandleDetailZone(data, false, request.ZoneToIds);
        await HandleVehicleType(data, request.VehicleTypeIds);

        _repository.transferDetailRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Transfer")
        };
    }

    public async Task HandleDetailZone(TransferDetail data, bool IsFromZone, List<Guid> ids)
    {
        var dataIds = ids.ToHashSet();
        foreach (var id in ids)
        {
            var existingZone = data.TransferDetailZone.Where(x => x.IsFromZone == IsFromZone).FirstOrDefault(p => p.TransferZoneId == id);

            if (existingZone == null)
            {
                data.TransferDetailZone.Add(new TransferDetailZone
                {
                    TransferDetailId = data.Id,
                    TransferZoneId = id,
                    IsDeleted = false
                });
            }
            else if (existingZone.IsDeleted)
            {
                existingZone.IsDeleted = false;
            }
        }

        foreach (var zone in data.TransferDetailZone.Where(p => p.IsFromZone == IsFromZone && !dataIds.Contains(p.TransferZoneId)))
        {
            zone.IsDeleted = true;
        }
    }
    public async Task HandleVehicleType(TransferDetail data, List<Guid> ids)
    {
        var dataIds = ids.ToHashSet();
        foreach (var id in ids)
        {
            var existVehicle = data.VehicleType.FirstOrDefault(p => p.VehicleTypeId == id);

            if (existVehicle == null)
            {
                data.VehicleType.Add(new TransferVehicleType
                {
                    TransferDetailId = data.Id,
                    VehicleTypeId = id,
                    IsDeleted = false
                });
            }
            else if (existVehicle.IsDeleted)
            {
                existVehicle.IsDeleted = false;
            }
        }

        foreach (var zone in data.VehicleType.Where(p => !dataIds.Contains(p.VehicleTypeId)))
        {
            zone.IsDeleted = true;
        }
    }
}