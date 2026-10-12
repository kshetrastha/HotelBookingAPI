using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.PackageMaster.Queries.CategoryList.Dto;
using hotelBooking.Shared.ResponseMessage;
using MediatR;

namespace hotelBooking.Application.Features.PackageMaster.Queries.CategoryList;
public class CategoryListQuery : PaginationModel, IRequest<ResponseModel<CategoryPaginationDto>>
{
    public string? Keyword { get; set; }
    public int ActiveStatus { get; set; }
}
public class CategoryListQueryHandler : IRequestHandler<CategoryListQuery, ResponseModel<CategoryPaginationDto>>
{
    private readonly IRepositoryManager _repository;
    public CategoryListQueryHandler(IRepositoryManager repository)
    {
        _repository = repository;
    }
    public async Task<ResponseModel<CategoryPaginationDto>> Handle(CategoryListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var data = await _repository.productCategoryRepository.GetList(request);
            return new ResponseModel<CategoryPaginationDto>
            {
                Succeeded = true,
                Message = MessageConstants.Fetched,
                Data = data
            };
        }
        catch (Exception)
        {
            throw;
        }
    }
}