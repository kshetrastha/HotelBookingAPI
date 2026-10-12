using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.CreateCategory;
public class CreateCategoryCommand : MasterCreateModel, IRequest<ResponseModel<string>>
{
}

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateCategoryCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<ProductCategory>(request);
        _repository.productCategoryRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.CreatedSuccess("Category"),
            Succeeded = true
        };
    }
}
