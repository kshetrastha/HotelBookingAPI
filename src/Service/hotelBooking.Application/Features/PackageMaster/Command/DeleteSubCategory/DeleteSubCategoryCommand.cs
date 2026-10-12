using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Command.DeleteSubCategory;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.DeleteSubCategory;
public class DeleteSubCategoryCommand : IRequest<ResponseModel<string>>
{
    public required Guid Id { get; set; }
}

public class DeleteSubCategoryCommandHandler : IRequestHandler<DeleteSubCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    public DeleteSubCategoryCommandHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<string>> Handle(DeleteSubCategoryCommand request, CancellationToken cancellationToken)
    {
        bool status = false;
        if (await _repository.productSubCategoryRepository.Delete(request.Id) > 0)
            status = true;
        return new ResponseModel<string>()
        {
            Succeeded = status,
            Message = status ? MessageConstants.Deleted : MessageConstants.Error
        };
    }
}
