using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.DeleteCategory;
public class DeleteCategoryCommand : IRequest<ResponseModel<string>>
{
    public required Guid Id { get; set; }
}

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    public DeleteCategoryCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }


    public async Task<ResponseModel<string>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        bool status = false;
        if (await _repository.productCategoryRepository.Delete(request.Id) > 0)
            status = true;
        return new ResponseModel<string>()
        {
            Succeeded = status,
            Message = status ? MessageConstants.Deleted : MessageConstants.Error
        };
    }
}