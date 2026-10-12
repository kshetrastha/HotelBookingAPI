using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.CreateTransferCancellation;
public class CreateTransferCancellationCommand : TransferCancellationCreateModel, IRequest<ResponseModel<string>>
{

}

public class CreateTransferCancellationCommandHandler : IRequestHandler<CreateTransferCancellationCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateTransferCancellationCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateTransferCancellationCommand request, CancellationToken cancellationToken)
    {
        TransferCancellation data = new();
        _mapper.Map(request, data);
        _repository.transferCancellationRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Cancellation")
        };
    }
}