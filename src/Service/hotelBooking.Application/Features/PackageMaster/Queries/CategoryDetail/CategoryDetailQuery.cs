using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Domain.Entities.PackageMaster.DataTransferObjects;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.CategoryDetail;
public class CategoryDetailQuery : IRequest<ResponseModel<ProductCategoryDto>>
{
    public Guid Id { get; set; }
}

public class CategoryDetailQueryHandler : IRequestHandler<CategoryDetailQuery, ResponseModel<ProductCategoryDto>>
{
    private readonly IRepositoryManager _repository;
    public CategoryDetailQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }

    public async Task<ResponseModel<ProductCategoryDto>> Handle(CategoryDetailQuery request, CancellationToken cancellationToken)
    {
        var data = await _repository.productCategoryRepository.Detail(request.Id);
        return new ResponseModel<ProductCategoryDto>()
        {
            Data = data,
            Succeeded = true,
            Message = MessageConstants.Fetched
        };
    }
}