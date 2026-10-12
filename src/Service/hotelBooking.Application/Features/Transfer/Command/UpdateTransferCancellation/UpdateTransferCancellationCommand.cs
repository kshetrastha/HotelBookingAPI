using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.Transfer.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.UpdateTransferCancellation;
public class UpdateTransferCancellationCommand : TransferCancellationCreateModel, IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}
public class UpdateTransferCancellationCommandHandler : IRequestHandler<UpdateTransferCancellationCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public UpdateTransferCancellationCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseModel<string>> Handle(UpdateTransferCancellationCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.transferCancellationRepository.FindById(request.Id);
        _mapper.Map(request, data);
        _repository.transferCancellationRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.UpdatedSuccess("Cancellation"),
            Succeeded = true,
        };
    }
}