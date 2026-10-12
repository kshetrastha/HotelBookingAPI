using AutoMapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Common;
using hotelBooking.Domain.Entities.PackageMaster.DatabaseModel;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Command.CreateSubCategory;
public class CreateSubCategoryCommand : MasterCreateModel, IRequest<ResponseModel<string>>
{
    public Guid ProductCategoryId { get; set; }
}

public class CreateSubCategoryCommandHandler : IRequestHandler<CreateSubCategoryCommand, ResponseModel<string>>
{
    private readonly IRepositoryManager _repository;
    private readonly IMapper _mapper;

    public CreateSubCategoryCommandHandler(IRepositoryManager repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<ResponseModel<string>> Handle(CreateSubCategoryCommand request, CancellationToken cancellationToken)
    {
        var data = _mapper.Map<ProductSubCategory>(request);
        _repository.productSubCategoryRepository.Create(data);
        await _repository.SaveAsync();
        return new ResponseModel<string>()
        {
            Message = MessageConstants.CreatedSuccess("Sub-Category"),
            Succeeded = true
        };
    }
}