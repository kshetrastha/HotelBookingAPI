using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.UpdateTransferPlace;
public class UpdateTransferPlaceCommand : TransferPlaceCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateTransferPlaceCommandHandler : IRequestHandler<UpdateTransferPlaceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;
    public UpdateTransferPlaceCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(UpdateTransferPlaceCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.transferPlaceRepository.FindById(request.Id);
        data = _mapper.Map(request, data);
        _repository.transferPlaceRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.UpdatedSuccess("Place")
        };
    }
}