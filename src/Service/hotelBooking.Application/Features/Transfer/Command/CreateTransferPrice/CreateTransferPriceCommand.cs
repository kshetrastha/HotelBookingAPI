using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DatabaseModel;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.CreateTransferPrice;
public class CreateTransferPriceCommand : TransferDetailPriceCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateTransferPriceCommandHandler : IRequestHandler<CreateTransferPriceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateTransferPriceCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(CreateTransferPriceCommand request, CancellationToken cancellationToken)
    {
        var transferPrice = _mapper.Map<TransferDetailPrice>(request);
        _repository.transferDetailPriceRepository.Create(transferPrice);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.CreatedSuccess("Price")
        };
    }
}
