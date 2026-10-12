using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.CreateTransferZone;
public class CreateTransferZoneCommand : TransferZoneCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateTransferZoneCommandHandler : IRequestHandler<CreateTransferZoneCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public CreateTransferZoneCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(CreateTransferZoneCommand request, CancellationToken cancellationToken)
    {
        var transferZone = _mapper.Map<TransferZone>(request);
        transferZone.PlaceList = new List<ZoneTransferPlace>();
        if (request.Places != null && request.Places.Any())
            foreach (var place in request.Places)
            {
                transferZone.PlaceList.Add(new ZoneTransferPlace()
                {
                    TransferPlaceId = place
                });
            }
        await _repository.transferZoneRepository.AddAsync(transferZone);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Zone")
        };
    }
}
