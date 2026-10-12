using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Application.Features.Transfer.Command.UpdateTransferZone;
public class UpdateTransferZoneCommand : TransferZoneCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateTransferZoneCommandHandler : IRequestHandler<UpdateTransferZoneCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public UpdateTransferZoneCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(UpdateTransferZoneCommand request, CancellationToken cancellationToken)
    {
        var data = await _repository.transferZoneRepository.FindByCondition(x => x.Id == request.Id, true).Include(x => x.PlaceList).FirstOrDefaultAsync();
        data = _mapper.Map(request, data);

        if (request?.Places != null || data?.PlaceList != null)
        {
            var requestIds = request?.Places?.ToHashSet() ?? new HashSet<Guid>();
            data.PlaceList ??= new List<ZoneTransferPlace>();

            // Add new places that don't exist yet
            foreach (var placeId in requestIds)
            {
                var existingPlace = data.PlaceList.FirstOrDefault(p => p.TransferPlaceId == placeId);

                if (existingPlace == null)
                {
                    data.PlaceList.Add(new ZoneTransferPlace
                    {
                        TransferPlaceId = placeId,
                        TransferZoneId = request.Id,
                        IsDeleted = false
                    });
                }
                else if (existingPlace.IsDeleted)
                {
                    existingPlace.IsDeleted = false;
                }
            }

            // Mark removed places as deleted
            foreach (var place in data.PlaceList.Where(p => !requestIds.Contains(p.TransferPlaceId)))
            {
                place.IsDeleted = true;
            }
        }

        _repository.transferZoneRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Zone")
        };
    }
}
