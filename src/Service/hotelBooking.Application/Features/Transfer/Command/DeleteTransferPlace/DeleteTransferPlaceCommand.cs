using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.Transfer.Command.DeleteTransferPlace;
public class DeleteTransferPlaceCommand : IRequest<ResponseModel<string>>
{
    public Guid Id { get; set; }
}

public class DeleteTransferPlaceCommandHandler : IRequestHandler<DeleteTransferPlaceCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    public DeleteTransferPlaceCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<string>> Handle(DeleteTransferPlaceCommand request, CancellationToken cancellationToken)
    {
        var data = _repository.transferPlaceRepository.FindById(request.Id);
        if (data == null)
        {
            return new ResponseModel<string>()
            {
                Succeeded = false,
                Message = "Data not found."
            };
        }
        data.IsDeleted = true;
        _repository.transferPlaceRepository.Update(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Succeeded = true,
            Message = MessageConstants.Deleted
        };
    }
}
