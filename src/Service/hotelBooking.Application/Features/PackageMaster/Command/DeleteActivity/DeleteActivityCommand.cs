using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.DeleteActivity;

public class DeleteActivityCommand : IRequest<ResponseModel<string>>
{
    public required Guid Id { get; set; }
}

public class DeleteActivityCommandHandler : IRequestHandler<DeleteActivityCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    public DeleteActivityCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(DeleteActivityCommand request, CancellationToken cancellationToken)
    {
        bool status = false;
        if (await _repository.masterActivityRepository.Delete(request.Id) > 0)
            status = true;
        return new ResponseModel<string>()
        {
            Succeeded = status,
            Message = status ? MessageConstants.Deleted : MessageConstants.Error
        };
    }
}
