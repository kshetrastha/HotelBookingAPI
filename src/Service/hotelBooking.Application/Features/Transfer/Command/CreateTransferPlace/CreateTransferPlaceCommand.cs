using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.CreateTransferPlace;
public class CreateTransferPlaceCommand : TransferPlaceCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateTransferPlaceCommandHandler : IRequestHandler<CreateTransferPlaceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateTransferPlaceCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateTransferPlaceCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<TransferPlace>(request);
        _repository.transferPlaceRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Place")
        };
    }
}
